using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CommandLine;
using Mma.Client.App.Exceptions;
using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Infrastructures;
using Mma.Client.Infrastructures.FileStorage;
using Mma.Client.Infrastructures.mapper;
using Mma.Client.Presentations;
using Mma.Client.Presentations.Exceptions;
using Mma.Client.Views;
using Serilog;
using ReservationManager = Mma.Client.Presentations.ReservationManager;

namespace Mma.Client.App;

/// <summary>
/// Classe principale de l'application.
/// </summary>
public partial class App : Application
{
    private static readonly ILogger Logger = new LoggerConfiguration()
        .WriteTo
        .Console()
        .WriteTo.File("log.txt")
        .CreateLogger();

    /// <summary>
    /// Initialise l'application.
    /// </summary>
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>
    /// Méthode appelée lorsque l'initialisation du framework est terminée.
    /// </summary>
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            Parser.Default.ParseArguments<Options>(desktop.Args)
                .WithNotParsed(errors =>
                {
                    Logger.Error("Errors in command-line args detected");
                    desktop.MainWindow = new Window();
                    desktop.MainWindow.Loaded += (f, r) => desktop.MainWindow.Close();
                })
                .WithParsed(options =>
                {
                    var desktopMainWindow = new MainWindow();
                    try
                    {
                        options.ValidateOptions();
                    }catch(InvalidArgumentsException e)
                    {
                        Logger.Information(e.Message);
                        Environment.Exit(1);
                    }

                    IUserAndRoomAdo<Room> roomRepository = new RoomRepository("Resources/rooms.csv");
                    IAllRooms allRooms = new AllRooms(roomRepository);
                    try
                    {
                        options.RoomValidator(allRooms, options.IdRoom);
                    }catch(RoomNotFoundException e)
                    {
                        Logger.Error(e.Message);
                        Environment.Exit(1);
                    }

                    //Les options sont valides
                    string idRoom = options.IdRoom;
                    string filePath = options.FilePath+"/calendar.ics";
                    //Création du fichier de calendrier
                    options.CreateCalendarFile(filePath);

                    //Initialisation des objets
                    IUserAndRoomAdo<User> userRepository = new UserRepository("Resources/users.csv");
                    ICalendarRepository calendarRepository = new CalendarRepository(filePath, userRepository);
                    IWorkingDaySlot workingDaySlot = new WorkingDaySlot();
                    IMyCalendar myCalendar = new MyCalendar(calendarRepository, workingDaySlot);
                    IAllUsers allUsers = new AllUsers(userRepository);
                    IEventDto mappers = new Mappers(userRepository);
                    UserValidator userValidator = new UserValidator(allUsers);
                    RoomValidator roomValidator = new RoomValidator(allRooms);
                    CapacityValidator capacityValidator = new CapacityValidator(allRooms);
                    AvailabilityValidator availabilityValidator = new AvailabilityValidator(myCalendar);
                    ReservationValidator validator = new ReservationValidator(userValidator, roomValidator, capacityValidator, availabilityValidator);
                    ReservationRequest request = new ReservationRequest(validator, mappers, calendarRepository);

                    ReservationManager reservationManager = new ReservationManager(request, desktopMainWindow, idRoom);
                    MainPresenterServices services = new MainPresenterServices(desktopMainWindow, allRooms, idRoom, reservationManager);

                    //Initialisation des présentateurs
                    var presenter = new MainPresenter(myCalendar, services);
                    TimeSlotManager timeSlotManager = new TimeSlotManager(myCalendar, desktopMainWindow, idRoom);
                    EventViewModelManager eventViewModelManager = new EventViewModelManager(myCalendar, services);
                    // Configurer la fenêtre principale
                    desktop.MainWindow = desktopMainWindow;
                    RefreshTimeSlotViewModel refreshTimeSlotViewModel = new RefreshTimeSlotViewModel(desktopMainWindow, timeSlotManager);
                    RefreshEventViewModel refreshEventViewModel = new RefreshEventViewModel(eventViewModelManager);
                    refreshEventViewModel.StartRefreshing();
                    refreshTimeSlotViewModel.StartRefreshing();

                    // Lancer le presenter après l'ouverture de la fenêtre
                    desktopMainWindow.Opened += (sender, args) => presenter.Launch();
                });
        }

        base.OnFrameworkInitializationCompleted();
    }
}

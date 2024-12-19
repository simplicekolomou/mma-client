using System;
using System.Data;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CommandLine;
using Mma.Client.App.Exceptions;
using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Ports;
using Mma.Client.Domains.Services;
using Mma.Client.Infrastructures.DbStorage;
using Mma.Client.Infrastructures.FileStorage;
using Mma.Client.Presentations;
using Mma.Client.Presentations.Exceptions;
using Mma.Client.Views;
using MySql.Data.MySqlClient;
using Serilog;
using ReservationManager = Mma.Client.Presentations.ReservationManager;

namespace Mma.Client.App
{
    /// <summary>
    /// Classe principale de l'application.
    /// </summary>
    public partial class App : Application
    {
        private string? _idRoom;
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
                            // Validation des options
                            options.ValidateOptions();
                        }
                        catch (InvalidArgumentsException e)
                        {
                            Logger.Information(e.Message);
                            Environment.Exit(1);
                        }

                        // Validation de l'existence de la salle
                        IUserAndRoomAdo<Room> roomRepository = new RoomRepository("Resources/rooms.csv");
                        try
                        {
                            options.RoomValidator(roomRepository, options.IdRoom);
                        }
                        catch (RoomNotFoundException e)
                        {
                            Logger.Error(e.Message);
                            Environment.Exit(1);
                        }
                        _idRoom = options.IdRoom;

                        if (!string.IsNullOrWhiteSpace(options.FilePath) && !string.IsNullOrWhiteSpace(options.IdRoom))
                        {
                            string filePath = options.FilePath + "/calendar.ics";
                            options.CreateCalendarFile(filePath);
                            InitializeFromFile(filePath, desktopMainWindow);
                        }
                        else if (!string.IsNullOrWhiteSpace(options.ConnectionString))
                        {
                            string connectionString = options.ConnectionString;
                            try
                            {
                                InitializeFromDatabase(connectionString, desktopMainWindow);
                            }
                            catch (DatabaseConnectionException)
                            {
                                Logger.Error("Impossible de se connecter à la base de données.");
                                Environment.Exit(1);
                            }
                        }
                        else
                        {
                            Logger.Error("Invalid options provided.");
                            Environment.Exit(1);
                        }

                        desktop.MainWindow = desktopMainWindow;
                    });
            }

            base.OnFrameworkInitializationCompleted();
        }

        private void InitializeFromFile(string filePath, MainWindow desktopMainWindow)
        {
            IUserAndRoomAdo<User> userRepository = new UserRepository("Resources/users.csv");
            ICalendarRepository calendarRepository = new CalendarRepository(filePath, userRepository);
            IServiceAdo serviceAdo = new ServiceRepository("Resources/services.csv");
            InitializeMainWindow(desktopMainWindow, calendarRepository, serviceAdo);
        }

        private void InitializeFromDatabase(string connectionString, MainWindow desktopMainWindow)
        {
            IConnectionManager connectionManager = new ConnectionManager(connectionString);
            IDbConnection connection = null;
            string providerName = "MySql.Data.MySqlClient";
            try
            {
                connection = connectionManager.CreateConnection(providerName);

            }
            catch (MySqlException)
            {
                throw new DatabaseConnectionException("Impossible de se connecter à la base de données.");
            }

            IReservationAdo reservationAdo = new ReservationAdoImp(connection, providerName, connectionManager);
            IServiceAdo serviceAdo = new ServiceAdoImp(connection);
            IReservationAndServiceAdo reservationServiceAdo = new ReservationAndServiceAdoImp(connection, connectionManager);
            ICalendarRepository calendarRepository = new ReservationService(reservationAdo, reservationServiceAdo, connectionManager);
            InitializeMainWindow(desktopMainWindow, calendarRepository, serviceAdo);
        }

        private void InitializeMainWindow(MainWindow desktopMainWindow, ICalendarRepository calendarRepository, IServiceAdo serviceAdo)
        {
            IWorkingDaySlot workingDaySlot = new WorkingDaySlot();
            IMyCalendar myCalendar = new MyCalendar(calendarRepository, workingDaySlot);
            IUserAndRoomAdo<User> users = new UserRepository("Resources/users.csv");
            IUserAndRoomAdo<Room> rooms = new RoomRepository("Resources/rooms.csv");
            UserValidator userValidator = new UserValidator(users);
            RoomValidator roomValidator = new RoomValidator(rooms);
            CapacityValidator capacityValidator = new CapacityValidator(rooms);
            AvailabilityValidator availabilityValidator = new AvailabilityValidator(myCalendar);
            ReservationValidator validator = new ReservationValidator(userValidator, roomValidator, capacityValidator, availabilityValidator);
            ReservationRequest request = new ReservationRequest(validator, calendarRepository);

            IReservationManager reservationManager = new ReservationManager(request, desktopMainWindow, _idRoom!);
            MainPresenterServices services = new MainPresenterServices(desktopMainWindow, rooms, _idRoom!, reservationManager);

            var presenter = new MainPresenter(myCalendar, services, serviceAdo);
            TimeSlotManager timeSlotManager = new TimeSlotManager(myCalendar, desktopMainWindow, _idRoom!);
            EventViewModelManager eventViewModelManager = new EventViewModelManager(myCalendar, services);

            RefreshTimeSlotViewModel refreshTimeSlotViewModel = new RefreshTimeSlotViewModel(desktopMainWindow, timeSlotManager);
            RefreshEventViewModel refreshEventViewModel = new RefreshEventViewModel(eventViewModelManager);
            refreshEventViewModel.StartRefreshing();
            refreshTimeSlotViewModel.StartRefreshing();

            desktopMainWindow.Opened += (sender, args) => presenter.Launch();
        }
    }
}

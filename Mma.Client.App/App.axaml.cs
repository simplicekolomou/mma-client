using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CommandLine;
using Mma.Client.App.Exceptions;
using Mma.Client.Domains;
using Mma.Client.Domains.entities;
using Mma.Client.Domains.Services;
using Mma.Client.Infrastructures;
using Mma.Client.Views;
using Serilog;

namespace Mma.Client.App;

public partial class App : Application
{
    private static readonly ILogger Logger = new LoggerConfiguration()
        .WriteTo
        .Console()
        .WriteTo.File("log.txt")
        .CreateLogger();
    private MainWindow? _mainWindow;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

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
                    try
                    {
                        options.ValidateOptions();
                    }catch(InvalidArgumentsException e)
                    {
                        Logger.Information(e.Message);
                        Environment.Exit(1);
                    }

                    //Les options sont valides
                    string idRoom = options.IdRoom;
                    string filePath = options.FilePath+"/calendar.ics";

                    //Création du fichier de calendrier
                    options.CreateCalendarFile(filePath);

                    //Initialisation des objets
                    ICalendarRepository calendarRepository = new CalendarRepository(filePath);
                    IWorkingDaySlot workingDaySlot = new WorkingDaySlot();
                    IMyCalendar myCalendar = new MyCalendar(calendarRepository, workingDaySlot);
                    ICsvRepository<Room> roomRepository = new RoomRepository("Resources/rooms.csv");
                    ICsvRepository<User> userRepository = new UserRepository("Resources/users.csv");
                    IAllRooms allRooms = new AllRooms(roomRepository);
                    IAllUsers allUsers = new AllUsers(userRepository);

                    //Initialisation des vues
                    _mainWindow = new MainWindow();
                    desktop.MainWindow = _mainWindow;
                });

        }

        base.OnFrameworkInitializationCompleted();
    }
}

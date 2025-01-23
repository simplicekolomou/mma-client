using System.ComponentModel;
using Mma.Client.Domains;
using Mma.Client.Presentations.ViewModels;
using NSubstitute;

namespace Mma.Client.Presentations.Tests.ViewModels;

[TestFixture]
[TestOf(typeof(TimeSlotViewModel))]
public class TimeSlotViewModelTest
{

    private TimeSlotViewModel _timeSlotViewModel;
    private INotifyPropertyChanged _propertyChangedNotifier;

    [SetUp]
    public void SetUp()
    {
        _propertyChangedNotifier = Substitute.For<INotifyPropertyChanged>();
        _timeSlotViewModel = new TimeSlotViewModel("08:00", Availability.Available);
    }

    /*[Test]
    public void Should_slot_raise_propertyChanged()
    {
        bool eventRaised = false;
        _timeSlotViewModel.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(TimeSlotViewModel.Slot))
            {
                eventRaised = true;
            }
        };

        _timeSlotViewModel.Slot = "09:00";

        Assert.That(eventRaised);
    }

    [Test]
    public void Should_raise_availability_propertyChanged()
    {
        bool eventRaised = false;
        _timeSlotViewModel.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(TimeSlotViewModel.Availability))
            {
                eventRaised = true;
            }
        };

        _timeSlotViewModel.Availability = Availability.Occupied;

        Assert.That(eventRaised);
    }

    [Test]
    public void Should_raise_date_propertyChanged()
    {
        bool eventRaised = false;
        _timeSlotViewModel.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(TimeSlotViewModel.Date))
            {
                eventRaised = true;
            }
        };

        _timeSlotViewModel.Date = DateOnly.FromDateTime(DateTime.Now.AddDays(1));

        Assert.That(eventRaised);
    }*/

    [Test]
    public void Should_returns_correct_slot()
    {
        var viewModel = new TimeSlotViewModel("08:00", Availability.Available);
        Assert.That("08:00".Equals(viewModel.Slot));
    }

    [Test]
    public void Should_returns_set_slot()
    {
        var viewModel = new TimeSlotViewModel("08:00", Availability.Available);
        viewModel.Slot = "09:00";
        Assert.That("09:00".Equals(viewModel.Slot));
    }


    [Test]
    public void Should_returns_correct_color()
    {
        _timeSlotViewModel.Availability = Availability.Available;
        Assert.That("#08fca4".Equals(_timeSlotViewModel.Color));

        _timeSlotViewModel.Availability = Availability.Occupied;
        Assert.That("#f905a3".Equals(_timeSlotViewModel.Color));
    }
}

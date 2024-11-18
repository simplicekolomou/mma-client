using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations.Tests.ViewModels;

[TestFixture]
[TestOf(typeof(EventViewModel))]
public class EventViewModelTest
{

    [Test]
    public void Should_initialize_properties()
    {
        // Arrange
        var description = "Meeting";
        var slot = "9:00 - 9:30";
        var nextEventSlot = "10:00 - 10:30";

        // Act
        var viewModel = new EventViewModel(description, slot, nextEventSlot);

        // Assert
        Assert.That(viewModel.Description, Is.EqualTo(description));
        Assert.That(viewModel.Slot, Is.EqualTo(slot));
        Assert.That(viewModel.NextEventSlot, Is.EqualTo(nextEventSlot));
    }

    [Test]
    public void Should_return_description_correcct_value()
    {
        // Arrange
        var description = "Test Description";
        var slot = "Test Slot";
        var nextEventSlot = "Next Test Slot";
        var viewModel = new EventViewModel(description, slot, nextEventSlot);

        // Act
        var result = viewModel.Description;

        // Assert
        Assert.That(description.Equals(result));
    }

    [Test]
    public void Should_return_slot_correct_value()
    {
        // Arrange
        var description = "Test Description";
        var slot = "Test Slot";
        var nextEventSlot = "Next Test Slot";
        var viewModel = new EventViewModel(description, slot, nextEventSlot);

        // Act
        var result = viewModel.Slot;

        // Assert
        Assert.That(slot.Equals(result));
    }

    [Test]
    public void Should_return_nextEventSlot_correct_value()
    {
        // Arrange
        var description = "Test Description";
        var slot = "Test Slot";
        var nextEventSlot = "Next Test Slot";
        var viewModel = new EventViewModel(description, slot, nextEventSlot);

        // Act
        var result = viewModel.NextEventSlot;

        // Assert
        Assert.That(nextEventSlot.Equals(result));
    }
}

using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations.Tests.ViewModels;

[TestFixture]
[TestOf(typeof(EventViewModel))]
public class EventViewModelTest
{

    [Test]
    public void Constructor_ShouldInitializeProperties()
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
}

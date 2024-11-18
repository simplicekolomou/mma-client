using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations.Tests.ViewModels;

[TestFixture]
[TestOf(typeof(RoomViewModel))]
public class RoomViewModelTest
{

    [Test]
    public void Constructor_ShouldInitializeProperties()
    {
        // Arrange
        var roomId = "R001";
        var roomName = "Conference Room";

        // Act
        var viewModel = new RoomViewModel(roomId, roomName);

        // Assert
        Assert.That(viewModel.IdRoom, Is.EqualTo(roomId));
        Assert.That(viewModel.NameRoom, Is.EqualTo(roomName));
    }
}

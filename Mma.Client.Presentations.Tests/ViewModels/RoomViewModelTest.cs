using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations.Tests.ViewModels;

[TestFixture]
[TestOf(typeof(RoomViewModel))]
public class RoomViewModelTest
{

    [Test]
    public void Should_initialize_properties()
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

    [Test]
    public void TestIdRoomProperty()
    {
        // Arrange
        var viewModel = new RoomViewModel("R01", "Room A");

        // Act
        viewModel.IdRoom = "R01";

        // Assert
        Assert.That("R01".Equals(viewModel.IdRoom));
    }

    [Test]
    public void TestNameRoomProperty()
    {
        // Arrange
        var viewModel = new RoomViewModel("1", "Room A");

        // Act
        viewModel.NameRoom = "Room B";

        // Assert
        Assert.That("Room B".Equals(viewModel.NameRoom));
    }


    /*[Test]
    public void should_setProperty_raisesPropertyChangedEvent()
    {
        // Arrange
        var viewModel = new RoomViewModel("1", "Room A");
        bool eventRaised = false;
        viewModel.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(RoomViewModel.IdRoom))
            {
                eventRaised = true;
            }
        };

        // Act
        viewModel.IdRoom = "2";

        // Assert
        Assert.That(eventRaised);
    }

    [Test]
    public void Should_setProperty_raisesPropertyChangedEvent()
    {
        // Arrange
        var viewModel = new RoomViewModel("1", "Room A");
        bool eventRaised = false;
        viewModel.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(RoomViewModel.NameRoom))
            {
                eventRaised = true;
            }
        };

        // Act
        viewModel.GetType().GetProperty(nameof(RoomViewModel.NameRoom))?.SetValue(viewModel, "Room B");

        // Assert
        Assert.That(eventRaised);
    }*/
}

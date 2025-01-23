using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations.Tests.ViewModels;

[TestFixture]
[TestOf(typeof(ServiceViewModel))]
public class ServiceViewModelTest
{
    [Test]
    public void Should_initialize_properties()
    {
        // Arrange
        var idService = 1;
        var description = "Test Service";

        // Act
        var viewModel = new ServiceViewModel(idService, description);

        // Assert
        Assert.That(viewModel.IdService, Is.EqualTo(idService));
        Assert.That(viewModel.Description, Is.EqualTo(description));
    }

    /*[Test]
    public void Should_setProperty_raisesPropertyChangedEvent_IsCheck()
    {
        // Arrange
        var viewModel = new ServiceViewModel(1, "Test Service");
        bool eventRaised = false;
        viewModel.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(ServiceViewModel.IsCheck))
            {
                eventRaised = true;
            }
        };

        // Act
        viewModel.IsCheck = true;

        // Assert
        Assert.That(eventRaised);
    }

    [Test]
    public void Should_setProperty_raisesPropertyChangedEvent_Description()
    {
        // Arrange
        var viewModel = new ServiceViewModel(1, "Test Service");
        bool eventRaised = false;
        viewModel.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(ServiceViewModel.Description))
            {
                eventRaised = true;
            }
        };

        // Act
        viewModel.Description = "Updated Service";

        // Assert
        Assert.That(eventRaised);
    }

    [Test]
    public void Should_setProperty_raisesPropertyChangedEvent_IdService()
    {
        // Arrange
        var viewModel = new ServiceViewModel(1, "Test Service");
        bool eventRaised = false;
        viewModel.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(ServiceViewModel.IdService))
            {
                eventRaised = true;
            }
        };

        // Act
        viewModel.IdService = 2;

        // Assert
        Assert.That(eventRaised);
    }*/
}

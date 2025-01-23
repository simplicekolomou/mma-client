using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations.Tests.ViewModels;

[TestFixture]
[TestOf(typeof(SlotViewModel))]
public class SlotViewModelTest
{

    [Test]
    public void Should_initialize_properties()
    {
        var start = new TimeOnly(8, 0);
        var end = new TimeOnly(9, 0);
        var viewModel = new SlotViewModel(start, end);
        Assert.That(viewModel.Start, Is.EqualTo(start));
        Assert.That(viewModel.End, Is.EqualTo(end));
    }

    [Test]
    public void Should_set_properties()
    {
        var viewModel = new SlotViewModel(new TimeOnly(8, 0), new TimeOnly(9, 0));
        TimeOnly start = new TimeOnly(10, 0);
        TimeOnly end = new TimeOnly(11, 0);
        viewModel.Start = start;
        viewModel.End = end;

        Assert.That(viewModel.Start.Equals(start));
        Assert.That(viewModel.End, Is.Not.EqualTo(new TimeOnly(9, 0)));
    }
}

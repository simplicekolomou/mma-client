namespace Mma.Client.Domains.Tests;

[TestFixture]
[TestOf(typeof(WorkingDaySlot))]
public class WorkingDaySlotTest
{

    [Test]
    public void GenerateSlots_WithValidRange_ReturnsCorrectSlots()
    {
        // Arrange
        var workingDaySlot = new WorkingDaySlot();
        var start = new TimeOnly(9, 0);
        var end = new TimeOnly(10, 0);

        // Act
        var slots = workingDaySlot.GenerateSlots(start, end);

        // Assert
        var enumerable = slots as Slot[] ?? slots.ToArray();
        Assert.That(enumerable.Count(), Is.EqualTo(2));
        Assert.That(new TimeOnly(9, 0), Is.EqualTo(enumerable.First().Start));
        Assert.That(new TimeOnly(9, 30), Is.EqualTo(enumerable.First().End));
        Assert.That(new TimeOnly(9, 30), Is.EqualTo(enumerable.Last().Start));
        Assert.That(new TimeOnly(10, 0), Is.EqualTo(enumerable.Last().End));
    }

    [Test]
    public void GenerateSlots_WithStartEqualToEnd_ReturnsEmptyList()
    {
        // Arrange
        var workingDaySlot = new WorkingDaySlot();
        var start = new TimeOnly(9, 0);
        var end = new TimeOnly(9, 0);

        // Act
        var slots = workingDaySlot.GenerateSlots(start, end);

        // Assert
        Assert.That(slots.Count(), Is.EqualTo(0));
    }

    [Test]
    public void GenerateSlots_WithStartAfterEnd_ReturnsEmptyList()
    {
        // Arrange
        var workingDaySlot = new WorkingDaySlot();
        var start = new TimeOnly(10, 0);
        var end = new TimeOnly(9, 0);

        // Act
        var slots = workingDaySlot.GenerateSlots(start, end);

        // Assert
        Assert.That(slots.Count(), Is.EqualTo(0));
    }


    [Test]
    public void GenerateSlots_DefaultRange_ReturnsCorrectSlots()
    {
        // Arrange
        var workingDaySlot = new WorkingDaySlot();

        // Act
        var slots = workingDaySlot.GenerateSlots();

        // Assert
        var enumerable = slots as Slot[] ?? slots.ToArray();
        Assert.That(enumerable.Count(), Is.EqualTo(18));
        Assert.That(new TimeOnly(8, 0), Is.EqualTo(enumerable.First().Start));
        Assert.That(new TimeOnly(8, 30), Is.EqualTo(enumerable.First().End));
        Assert.That(new TimeOnly(16, 30), Is.EqualTo(enumerable.Last().Start));
        Assert.That(new TimeOnly(17, 0), Is.EqualTo(enumerable.Last().End));
    }
}

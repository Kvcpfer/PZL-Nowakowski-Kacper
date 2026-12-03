using TaskFlow.Api.Domain;
using TaskFlow.Api.Services.Priority;
using TaskStatus = TaskFlow.Api.Domain.TaskStatus;

namespace TaskFlow.Tests.Unit;

[Trait("Category", "Unit")]
public class PriorityStrategyTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(-1, TaskPriority.High)]
    [InlineData(0, TaskPriority.High)]
    [InlineData(24, TaskPriority.High)]
    [InlineData(25, TaskPriority.Normal)]
    [InlineData(72, TaskPriority.Normal)]
    [InlineData(73, TaskPriority.Low)]
    public void Calculate_DueDateBoundary_ReturnsExpectedPriority(int hours, TaskPriority expected)
    {
        // Arrange
        var task = new TaskItem { Title = "Test", Project = new Project { Name = "Test" }, DueDate = Now.AddHours(hours) };
        var strategy = new DueDatePriorityStrategy();

        // Act
        var result = strategy.Calculate(task, Now);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Calculate_WithoutDueDate_ReturnsLow()
    {
        var task = new TaskItem { Title = "Test", Project = new Project { Name = "Test" } };
        var strategy = new DueDatePriorityStrategy();

        var result = strategy.Calculate(task, Now);

        Assert.Equal(TaskPriority.Low, result);
    }

    [Fact]
    public void Calculate_DoneWithOverdueDate_ReturnsLow()
    {
        var task = new TaskItem { Title = "Test", Project = new Project { Name = "Test" }, DueDate = Now.AddDays(-1), Status = TaskStatus.Done };
        var strategy = new DueDatePriorityStrategy();

        var result = strategy.Calculate(task, Now);

        Assert.Equal(TaskPriority.Low, result);
    }
}

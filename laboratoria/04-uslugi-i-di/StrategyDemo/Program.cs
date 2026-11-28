using StrategyExercise;

var now = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
var task = new PriorityData(now.AddDays(2), true, "Bug");
ITaskPriorityStrategy[] strategies =
[
    new DueDatePriorityStrategy(),
    new ClientPriorityStrategy(),
    new TaskTypePriorityStrategy()
];

foreach (var strategy in strategies)
    Console.WriteLine($"{strategy.GetType().Name} - {strategy.Calculate(task, now)}");

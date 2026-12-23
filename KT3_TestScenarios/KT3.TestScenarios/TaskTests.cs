static class TaskTests
{
    private static readonly DateTime Day = new(2026, 12, 17);

    public static (string, Func<bool>)[] Scenarios() =>
    [
        ("З1. Создание задачи с описанием, дедлайном и приоритетом", () =>
        {
            var board = new Board();
            var item = board.Add("Отчёт", "Собрать данные", Day, 2, "Анна");
            return board.Items.Single() == new WorkItem("Отчёт", "Собрать данные", Day, 2, "В работе");
        }),
        ("З2. Дедлайн создаёт событие календаря", () =>
        {
            var board = new Board();
            board.Add("Отчёт", "Собрать данные", Day, 2, "Анна");
            return board.Calendar.Single() == ("Отчёт", Day);
        }),
        ("З3. Изменение статуса влияет на фильтрацию", () =>
        {
            var board = new Board();
            var item = board.Add("Отчёт", "", Day, 2, "Анна");
            board.Add("Письмо", "", Day, 1, "Анна");
            var done = board.Complete(item, Day, 45, "Иван");
            return board.Filter("Выполнено", 2).Single() == done
                && !board.Filter("В работе", 2).Any();
        }),
        ("З4. Отчёт включает границы периода и длительность", () =>
        {
            var board = new Board();
            board.Complete(board.Add("В начале", "", Day, 1, "Анна"), Day, 20, "Анна");
            board.Complete(board.Add("В конце", "", Day, 1, "Анна"), Day.AddDays(1), 45, "Анна");
            board.Complete(board.Add("До периода", "", Day, 1, "Анна"), Day.AddDays(-1), 10, "Анна");
            board.Add("В работе", "", Day, 1, "Анна");
            var report = board.Report(Day, Day.AddDays(1));
            return report.Select(x => x.Minutes).SequenceEqual(new[] { 20, 45 })
                && board.CountByStatus()["В работе"] == 1;
        }),
        ("З5. Удалённая задача пропадает из списка и календаря", () =>
        {
            var board = new Board();
            var item = board.Add("Отчёт", "", Day, 2, "Анна");
            board.Delete(item, "Иван");
            return board.Items.Count == 0 && board.Calendar.Count == 0;
        }),
        ("З6. История сохраняет операцию, пользователя и время", () =>
        {
            var board = new Board();
            var item = board.Add("Отчёт", "", Day, 2, "Анна");
            var done = board.Complete(item, Day, 45, "Иван");
            board.Delete(done, "Иван");
            return board.History.Select(x => (x.Action, x.User)).SequenceEqual(
                new[] { ("Создание", "Анна"), ("Изменение", "Иван"), ("Удаление", "Иван") })
                && board.History.All(x => x.Time != default);
        })
    ];

    private record WorkItem(string Title, string Description, DateTime Deadline, int Priority, string Status);
    private record Completion(string Title, DateTime Date, int Minutes);

    private class Board
    {
        public List<WorkItem> Items { get; } = [];
        public List<(string Title, DateTime Deadline)> Calendar { get; } = [];
        public List<(string Action, string User, DateTime Time)> History { get; } = [];
        private readonly List<Completion> completions = [];

        public WorkItem Add(string title, string description, DateTime deadline, int priority, string user)
        {
            var item = new WorkItem(title, description, deadline, priority, "В работе");
            Items.Add(item);
            Calendar.Add((title, deadline));
            History.Add(("Создание", user, DateTime.UtcNow));
            return item;
        }

        public WorkItem Complete(WorkItem item, DateTime date, int minutes, string user)
        {
            var done = item with { Status = "Выполнено" };
            Items[Items.IndexOf(item)] = done;
            completions.Add(new Completion(item.Title, date, minutes));
            History.Add(("Изменение", user, DateTime.UtcNow));
            return done;
        }

        public void Delete(WorkItem item, string user)
        {
            Items.Remove(item);
            Calendar.Remove((item.Title, item.Deadline));
            History.Add(("Удаление", user, DateTime.UtcNow));
        }

        public IEnumerable<WorkItem> Filter(string status, int priority) =>
            Items.Where(x => x.Status == status && x.Priority == priority);

        public List<Completion> Report(DateTime start, DateTime end) =>
            completions.Where(x => x.Date.Date >= start.Date && x.Date.Date <= end.Date).ToList();

        public Dictionary<string, int> CountByStatus() =>
            Items.GroupBy(x => x.Status).ToDictionary(group => group.Key, group => group.Count());
    }
}

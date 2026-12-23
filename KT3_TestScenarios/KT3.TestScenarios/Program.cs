using System.Text;

Console.OutputEncoding = Encoding.UTF8;
int failed = Run("Вариант 1. Интернет-магазин", ShopTests.Scenarios());
failed += Run("Вариант 2. Управление задачами", TaskTests.Scenarios());
return failed == 0 ? 0 : 1;

static int Run(string title, (string Name, Func<bool> Test)[] scenarios)
{
    Console.WriteLine(title);
    int passed = 0;
    foreach (var (name, test) in scenarios)
    {
        try
        {
            if (!test())
                throw new InvalidOperationException("Результат не совпал с ожидаемым");
            passed++;
            Console.WriteLine($"[OK] {name}");
        }
        catch (Exception error)
        {
            Console.WriteLine($"[FAIL] {name}: {error.Message}");
        }
    }

    Console.WriteLine($"Пройдено {passed} из {scenarios.Length}\n");
    return scenarios.Length - passed;
}

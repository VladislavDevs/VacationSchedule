namespace VacationSchedule
{
    internal class Program
    {
        //Сотрудники.
        private static readonly List<string> Employees = new List<string>
        {
            "Иванов Иван Иванович",
            "Петров Петр Петрович",
            "Юлина Юлия Юлиановна",
            "Сидоров Сидор Сидорович",
            "Павлов Павел Павлович",
            "Георгиев Георг Георгиевич"
        };

        //Возможная длительность отпуска.
        private static readonly int[] AllowedDurations = [7, 14];

        // Общее количество дней отпуска на сотрудника
        private const int TotalVacationDays = 28;

        private static readonly Random Rnd = new Random();

        static void Main(string[] args)
        {
            var employeeVacations = new Dictionary<string, List<DateTime>>();
            foreach (var emp in Employees)
                employeeVacations[emp] = new List<DateTime>();

            var usedDays = new List<DateTime>();
            var shuffledEmployees = Employees.OrderBy(x => Rnd.Next()).ToList();

            // Максимальное количество попыток для поиска свободного интервала (Добавил на случай зацикливания).
            const int maxAttempts = 10000;

            foreach (var employee in shuffledEmployees)
            {
                var remaining = TotalVacationDays;

                while (remaining > 0)
                {
                    // Определяем длительность текущего отпуска
                    int duration;

                    // Определяем длительность текущего отпуска.
                    if (remaining >= 14)
                    {
                        duration = AllowedDurations[Rnd.Next(AllowedDurations.Length)];

                        //Если отпускных дней осталось меньше 7, то выдается 7 дней.
                        if (duration > remaining)
                            duration = 7;
                    }
                    else
                        duration = 7;

                    var foundDay = false;
                    var attempts = 0;

                    while (!foundDay && attempts < maxAttempts)
                    {
                        var start = GetRandomWorkday(DateTime.Now.Year, duration);

                        //Если не нашел ни одного рабочего дня.
                        if (start == DateTime.MinValue) break;

                        var isFreeDay = true;

                        for (var i = 0; i < duration; i++)
                        {
                            var day = start.AddDays(i);

                            if (usedDays.Contains(day))
                            {
                                isFreeDay = false;
                                break;
                            }
                        }

                        if (isFreeDay)
                        {
                            for (var i = 0; i < duration; i++)
                            {
                                var day = start.AddDays(i);
                                usedDays.Add(day);
                                employeeVacations[employee].Add(day);
                            }
                            remaining -= duration;
                            foundDay = true;
                        }

                        attempts++;
                    }

                    if (!foundDay)
                    {
                        Console.WriteLine($"Не удалось найти свободный день для отпуска сотрудника {employee} (осталось {remaining} дней).");
                        break;
                    }
                }

            }

            #region Вывод результатов.
            Console.WriteLine("График отпусков на текущий год:\n");
            foreach (var emp in Employees)
            {
                Console.WriteLine($"{emp}:");

                var days = employeeVacations[emp].OrderBy(d => d).ToList();


                if (days.Count == 0)
                    Console.WriteLine("  Отпуск не назначен");
                else
                {
                    var intervals = GroupContinuousDays(days);
                    foreach (var interval in intervals)
                    {
                        if (interval.Start == interval.End)
                            Console.WriteLine($"  {interval.Start.ToString("dd.MM.yyyy")}");
                        else
                            Console.WriteLine($"  с {interval.Start.ToString("dd.MM.yyyy")} по {interval.End.ToString("dd.MM.yyyy")}");
                    }
                }

                Console.WriteLine();
            }

            Console.ReadKey();

            #endregion
        }

        /// <summary>
        /// Возвращает случайный рабочий день.
        /// </summary>
        private static DateTime GetRandomWorkday(int year, int duration)
        {
            var startOfYear = new DateTime(year, 1, 1);
            var endOfYear = new DateTime(year, 12, 31);
            var latestStart = endOfYear.AddDays(-duration + 1);
            var availableStarts = new List<DateTime>();

            for (var date = startOfYear; date <= latestStart; date = date.AddDays(1))
            {
                if (IsWorkday(date))
                    availableStarts.Add(date);
            }

            if (availableStarts.Count == 0)
                return DateTime.MinValue;

            return availableStarts[Rnd.Next(availableStarts.Count)];
        }

        /// <summary>
        /// Является ли день рабочим.
        /// </summary>
        private static bool IsWorkday(DateTime date) => date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday;



        /// <summary>
        /// Группирует список дат в непрерывные интервалы.
        /// </summary>
        private static List<(DateTime Start, DateTime End)> GroupContinuousDays(List<DateTime> days)
        {
            if (days.Count == 0) return new List<(DateTime, DateTime)>();

            var sorted = days.OrderBy(d => d).ToList();
            var intervals = new List<(DateTime, DateTime)>();

            var start = sorted[0];
            var end = sorted[0];

            for (int i = 1; i < sorted.Count; i++)
            {
                if (sorted[i] == end.AddDays(1))
                    end = sorted[i];
                else
                {
                    intervals.Add((start, end));
                    start = sorted[i];
                    end = sorted[i];
                }
            }

            intervals.Add((start, end));

            return intervals;
        }
    }
}
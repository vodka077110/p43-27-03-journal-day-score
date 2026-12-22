class Program
{
    // 1) Итоговый балл работы по правилам нашей практики:
    //    - работа не сдана (Score = -1) → 0;
    //    - команда не объяснила код на защите (Defended = false) → −20;
    //    - сдано после практики (Late = true) → −10;
    //    - меньше 0 балл не бывает.
    // Пример: балл 100, не защитили, сдали поздно → 100 − 20 − 10 = 70
    static int FinalScore(Work w)
    {
        if (w.Score == -1) // не сдано
            return 0;

        int score = w.Score;
        if (!w.Defended)
            score -= 20;
        if (w.Late)
            score -= 10;

        return score < 0 ? 0 : score; // меньше 0 не бывает
    }

    // 2) Балл команды team за день: среднее итоговых баллов (FinalScore) по всем заданиям tasks.
    //    Если работы команды по заданию нет в works — за него 0.
    //    Среднее округляется до целого, половина — вверх:
    //    (int)Math.Round(среднее, MidpointRounding.AwayFromZero)
    // Пример: 100, 95 и 90 → 95
    static int DayScore(Work[] works, int team, int[] tasks)
    {
        int sum = 0;
        foreach (int task in tasks)
        {
            // Ищем работу команды по этому заданию; если её нет, к сумме ничего не добавится
            foreach (Work w in works)
            {
                if (w.Team == team && w.Task == task)
                {
                    sum += FinalScore(w);
                    break;
                }
            }
        }

        // Делим на число всех заданий; double нужен, чтобы не потерять дробную часть
        double average = (double)sum / tasks.Length;
        return (int)Math.Round(average, MidpointRounding.AwayFromZero);
    }

    // 3) Оценка по баллу: 90 и выше → 5, 75–89 → 4, 50–74 → 3, ниже 50 → 2.
    static int Mark(int score)
    {
        if (score >= 90) return 5;
        if (score >= 75) return 4;
        if (score >= 50) return 3;
        return 2;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Check("FinalScore(100, защитили, вовремя)", FinalScore(new Work(1, 1, 100, true, false)), 100);
        Check("FinalScore(100, не защитили, вовремя)", FinalScore(new Work(1, 1, 100, false, false)), 80);
        Check("FinalScore(100, защитили, поздно)", FinalScore(new Work(1, 1, 100, true, true)), 90);
        Check("FinalScore(100, не защитили, поздно)", FinalScore(new Work(1, 1, 100, false, true)), 70);
        Check("FinalScore(не сдано)", FinalScore(new Work(1, 1, -1, false, true)), 0);
        Check("FinalScore(15, не защитили, поздно)", FinalScore(new Work(1, 1, 15, false, true)), 0);

        Work[] w = OurGroup.Works;
        int[] day = OurGroup.DayTasks;
        Check("DayScore(команда 1)", DayScore(w, 1, day), 95);
        Check("DayScore(команда 2)", DayScore(w, 2, day), 68);
        Check("DayScore(команда 3)", DayScore(w, 3, day), 80);
        Check("DayScore(команда 4, одно задание не сдано)", DayScore(w, 4, day), 55);
        Check("DayScore(команда 5, ничего не сдано)", DayScore(w, 5, day), 0);
        Work[] half = { new Work(7, 1, 90, true, false), new Work(7, 2, 85, true, false) };
        Check("DayScore(90 и 85, среднее 87,5)", DayScore(half, 7, new[] { 1, 2 }), 88);

        Check("Mark(95)", Mark(95), 5);
        Check("Mark(90)", Mark(90), 5);
        Check("Mark(89)", Mark(89), 4);
        Check("Mark(75)", Mark(75), 4);
        Check("Mark(74)", Mark(74), 3);
        Check("Mark(50)", Mark(50), 3);
        Check("Mark(49)", Mark(49), 2);
        Check("Mark(0)", Mark(0), 2);

        Console.WriteLine();
        Console.WriteLine($"Журнал группы {OurGroup.Name}, задания {string.Join(", ", day)}:");
        for (int team = 1; team <= OurGroup.Teams; team++)
        {
            int score = DayScore(w, team, day);
            Console.WriteLine($"Команда {team}: балл дня {score}, оценка {Mark(score)}");
        }
    }

    static void Check(string what, int result, int expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}");
    }
}

using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("==============Меню==============");
            Console.WriteLine("1. Отгадай ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Сортировка массива");
            Console.WriteLine("4. Выход");
            Console.Write("\nВыберите пункт меню: ");

            int choice = ReadInt();

            switch (choice)
            {
                case 1:
                    PlayGame();
                    break;
                case 2:
                    Author();
                    break;
                case 3:
                    Arrays();
                    break;
                case 4:
                    exit = ExitProgram();
                    break;
                default:
                    Console.WriteLine("Ошибка! Выберите пункт от 1 до 4\n");
                    break;
            }
        }
    }

    // Ввод целого числа
    static int ReadInt()
    {
        int number;
        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.WriteLine("Ошибка! Введите целое число");
            Console.Write("Повторите ввод: ");
        }
        return number;
    }

    // Ввод вещественного числа
    static double ReadDouble(string message)
    {
        double number;
        Console.Write(message);
        while (!double.TryParse(Console.ReadLine(), out number))
        {
            Console.WriteLine("Ошибка! Введите число.");
            Console.Write(message);
        }
        return number;
    }

    // Ввод положительной длины массива
    static int ReadArrayLength()
    {
        int n;
        do
        {
            Console.Write("Введите размер массива (целое число больше 0): ");
            n = ReadInt();
            if (n <= 0)
            {
                Console.WriteLine("Ошибка! Размер массива должен быть больше 0.");
            }
        } while (n <= 0);
        return n;
    }

    // Игра «Отгадай ответ»
    static void PlayGame()
    {
        Console.WriteLine("\n=== Игра: Отгадай ответ ===");
        double a = ReadDouble("Введите значение a: ");
        while (Math.Abs(Math.Sin(a) + 1) < 0.0000001)
        {
            Console.WriteLine("WARNING! sin(a) + 1 не должно быть равно 0!");
            a = ReadDouble("Введите значение a заново: ");
        }

        double b = ReadDouble("Введите значение b: ");
        while (b <= 0)
        {
            Console.WriteLine("WARNING! b должно быть больше 0!");
            b = ReadDouble("Введите значение b заново: ");
        }

        double correctAnswer = CalculateFunction(a, b);
        Console.WriteLine("\nЗадание: π * (ln(b^5)/(sin(a)+1))");
        Console.WriteLine($"Значение a: {a}");
        Console.WriteLine($"Значение b: {b}");
        GuessGame(correctAnswer);
    }

    // Вычисление значения функции
    static double CalculateFunction(double a, double b)
    {
        double result = Math.PI * (Math.Log(Math.Pow(b, 5)) / (Math.Sin(a) + 1));
        return Math.Round(result, 2);
    }

    // Логика игры угадай
    static void GuessGame(double correctAnswer)
    {
        int attempts = 3;
        bool guessed = false;
        Console.WriteLine($"\nУ вас есть {attempts} попытки, чтобы угадать ответ.");
        Console.WriteLine("(Ответ округляется до 2 знаков после запятой)\n");

        while (attempts > 0 && !guessed)
        {
            double userAnswer = ReadDouble("Введите ваш ответ: ");
            userAnswer = Math.Round(userAnswer, 2);

            if (userAnswer == correctAnswer)
            {
                Console.WriteLine("YOU WIN!");
                guessed = true;
            }
            else
            {
                attempts--;
                if (attempts > 0)
                {
                    Console.WriteLine($"Неверно! У вас осталось {attempts} попытки.");
                    Console.WriteLine("Попробуйте ещё раз.\n");
                }
            }
        }

        if (!guessed)
        {
            Console.WriteLine($"YOU LOSE!\nПравильный ответ: {correctAnswer}\n");
        }
    }

    // Инфа об авторе
    static void Author()
    {
        Console.WriteLine("\nАвтор: Акбарова Севара");
        Console.WriteLine("Группа: 6106-09.03.01D\n");
    }

    // Меню сортировки массива
    static void Arrays()
    {
        Console.WriteLine("\n=== Сортировка массива ===");
        Console.WriteLine("1. Пузырьковая сортировка");
        Console.WriteLine("2. Сортировка вставками");
        Console.WriteLine("3. Сравнить обе сортировки");
        Console.Write("Выберите вариант сортировки: ");

        int variant = ReadInt();
        while (variant < 1 || variant > 3)
        {
            Console.WriteLine("Ошибка! Введите число от 1 до 3.");
            Console.Write("Выберите вариант сортировки: ");
            variant = ReadInt();
        }

        int n = ReadArrayLength();
        int[] array = CreateArray(n);

        Console.WriteLine("\nИсходный массив:");
        PrintArray(array);

        if (variant == 1)
        {
            int[] arr = CopyArray(array);
            Stopwatch sw = Stopwatch.StartNew();
            arr = BubbleSort(arr);
            sw.Stop();

            Console.WriteLine("\nМассив после пузырьковой сортировки:");
            PrintArray(arr);
            Console.WriteLine("Время выполнения пузырьковой сортировки: " + sw.Elapsed.TotalMilliseconds + " мс\n");
        }
        else if (variant == 2)
        {
            int[] arr = CopyArray(array);
            Stopwatch sw = Stopwatch.StartNew();
            arr = InsertionSort(arr);
            sw.Stop();

            Console.WriteLine("\nМассив после сортировки вставками:");
            PrintArray(arr);
            Console.WriteLine("Время выполнения сортировки вставками: " + sw.Elapsed.TotalMilliseconds + " мс\n");
        }
        else if (variant == 3)
        {
            int[] arr1 = CopyArray(array);
            int[] arr2 = CopyArray(array);

            Stopwatch sw1 = Stopwatch.StartNew();
            arr1 = BubbleSort(arr1);
            sw1.Stop();

            Stopwatch sw2 = Stopwatch.StartNew();
            arr2 = InsertionSort(arr2);
            sw2.Stop();

            Console.WriteLine("\nМассив после пузырьковой сортировки:");
            PrintArray(arr1);
            Console.WriteLine("Время выполнения пузырьковой сортировки: " + sw1.Elapsed.TotalMilliseconds + " мс\n");

            Console.WriteLine("Массив после сортировки вставками:");
            PrintArray(arr2);
            Console.WriteLine("Время выполнения сортировки вставками: " + sw2.Elapsed.TotalMilliseconds + " мс\n");

            if (sw1.Elapsed.TotalMilliseconds < sw2.Elapsed.TotalMilliseconds)
            {
                Console.WriteLine("Пузырьковая сортировка быстрее сортировки вставками.");
            }
            else if (sw1.Elapsed.TotalMilliseconds > sw2.Elapsed.TotalMilliseconds)
            {
                Console.WriteLine("Сортировка вставками быстрее пузырьковой сортировки.");
            }
            else
            {
                Console.WriteLine("Обе сортировки выполняются за одинаковое время.");
            }
        }
    }

    // Создание и заполнение массива
    static int[] CreateArray(int n)
    {
        int[] array = new int[n];
        Random rand = new Random();
        for (int i = 0; i < n; i++)
        {
            array[i] = rand.Next(-100, 101);
        }
        return array;
    }

    // Создание копии массива
    static int[] CopyArray(int[] array)
    {
        int[] newArray = (int[])array.Clone();
        return newArray;
    }

    // Вывод массива
    static void PrintArray(int[] array)
    {
        if (array.Length > 10)
        {
            Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
        }
        else
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i] + " ");
            }
            Console.WriteLine();
        }
    }

    // Пузырьковая сортировка
    static int[] BubbleSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
        return arr;
    }

    // Сортировка вставками
    static int[] InsertionSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 1; i < n; i++)
        {
            int key = arr[i];
            int j = i - 1;
            while (j >= 0 && arr[j] > key)
            {
                arr[j + 1] = arr[j];
                j--;
            }
            arr[j + 1] = key;
        }
        return arr;
    }

    // Выход из программы
    static bool ExitProgram()
    {
        Console.Write("\nВы действительно хотите выйти? (д/н): ");
        string answer = Console.ReadLine()?.Trim().ToLower() ?? "";
        while (answer != "д" && answer != "н")
        {
            Console.WriteLine("Ошибка! Введите 'д' или 'н'.");
            Console.Write("Вы действительно хотите выйти? (д/н): ");
            answer = Console.ReadLine()?.Trim().ToLower() ?? "";
        }

        if (answer == "д")
        {
            Console.WriteLine("\nВыход из программы...");
            return true;
        }
        else
        {
            Console.WriteLine("Выход отменён.\n");
            return false;
        }
    }
}

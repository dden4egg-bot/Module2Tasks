using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Module2Tasks
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Якщо передано аргументи командного рядка – запускаємо завдання 8 або 9
            if (args.Length > 0)
            {
                if (args.Length == 2) // Завдання 8: рядок і ключ
                {
                    Task8(args);
                }
                else if (args.Length == 3) // Завдання 9: рядки, стовпці, множник
                {
                    Task9(args);
                }
                else
                {
                    Console.WriteLine("Невірна кількість аргументів. Для завдання 8: <рядок> <зсув>. Для завдання 9: <рядки> <стовпці> <множник>.");
                }
                Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
                Console.ReadKey();
                return;
            }

            // Інакше – звичайне меню для всіх завдань
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Модуль 2 – Масиви та рядки");
                Console.WriteLine("Оберіть завдання (1-9) або 0 для виходу:");
                string choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1": Task1(); break;
                    case "2": Task2(); break;
                    case "3": Task3(); break;
                    case "4": Task4(); break;
                    case "5": Task5(); break;
                    case "6": Task6(); break;
                    case "7": Task7(); break;
                    case "8": Console.WriteLine("Для завдання 8 запустіть програму з аргументами командного рядка: <рядок> <зсув>"); break;
                    case "9": Console.WriteLine("Для завдання 9 запустіть програму з аргументами: <рядки> <стовпці> <множник>"); break;
                    default: Console.WriteLine("Невірний вибір."); break;
                }
                Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                Console.ReadKey();
            }
        }

        // ------------------------------------------------------------
        // Завдання 1
        // ------------------------------------------------------------
        static void Task1()
        {
            double[] A = new double[5];
            double[,] B = new double[3, 4];
            Random rand = new Random();

            // Введення масиву A з клавіатури
            Console.WriteLine("Введіть 5 елементів масиву A (дробові числа):");
            for (int i = 0; i < A.Length; i++)
            {
                Console.Write($"A[{i}] = ");
                while (!double.TryParse(Console.ReadLine(), out A[i]))
                {
                    Console.Write("Невірне число, спробуйте ще: ");
                }
            }

            // Заповнення масиву B випадковими числами (від -100 до 100)
            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    B[i, j] = rand.NextDouble() * 200 - 100; // діапазон [-100, 100]
                }
            }

            // Виведення масивів
            Console.WriteLine("\nМасив A (одним рядком):");
            foreach (var item in A) Console.Write($"{item:F2} ");
            Console.WriteLine();

            Console.WriteLine("\nМасив B (матриця):");
            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    Console.Write($"{B[i, j],8:F2}");
                }
                Console.WriteLine();
            }

            // Загальний максимум, мінімум, сума, добуток
            double max = A[0], min = A[0], sum = 0, product = 1;
            // Перебираємо A
            foreach (var x in A)
            {
                if (x > max) max = x;
                if (x < min) min = x;
                sum += x;
                product *= x;
            }
            // Перебираємо B
            foreach (var x in B)
            {
                if (x > max) max = x;
                if (x < min) min = x;
                sum += x;
                product *= x;
            }

            // Сума парних елементів масиву A (парні за індексом або значенням? зазвичай за значенням - парне число)
            double sumEvenA = 0;
            foreach (var x in A)
            {
                if (Math.Abs(x % 2) < 1e-9) // враховуємо похибку для double
                    sumEvenA += x;
            }

            // Сума непарних стовпців масиву B (стовпці з індексом 1,3? зазвичай нумерація з 1, тому непарні номери – 1,3)
            double sumOddColumnsB = 0;
            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    if ((j + 1) % 2 != 0) // стовпець з непарним номером (1,3)
                        sumOddColumnsB += B[i, j];
                }
            }

            Console.WriteLine($"\nЗагальний максимум: {max:F2}");
            Console.WriteLine($"Загальний мінімум: {min:F2}");
            Console.WriteLine($"Загальна сума: {sum:F2}");
            Console.WriteLine($"Загальний добуток: {product:F2}");
            Console.WriteLine($"Сума парних елементів масиву A: {sumEvenA:F2}");
            Console.WriteLine($"Сума непарних стовпців масиву B: {sumOddColumnsB:F2}");
        }

        // ------------------------------------------------------------
        // Завдання 2
        // ------------------------------------------------------------
        static void Task2()
        {
            int size = 5;
            int[,] matrix = new int[size, size];
            Random rand = new Random();

            // Заповнення випадковими числами від -100 до 100
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    matrix[i, j] = rand.Next(-100, 101);

            // Виведення матриці
            Console.WriteLine("Згенерована матриця 5x5:");
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                    Console.Write($"{matrix[i, j],5}");
                Console.WriteLine();
            }

            // Пошук індексів мінімального та максимального елементів
            int minRow = 0, minCol = 0, maxRow = 0, maxCol = 0;
            int minVal = matrix[0, 0], maxVal = matrix[0, 0];
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (matrix[i, j] < minVal)
                    {
                        minVal = matrix[i, j];
                        minRow = i; minCol = j;
                    }
                    if (matrix[i, j] > maxVal)
                    {
                        maxVal = matrix[i, j];
                        maxRow = i; maxCol = j;
                    }
                }
            }

            Console.WriteLine($"Мінімум: {minVal} на позиції ({minRow},{minCol})");
            Console.WriteLine($"Максимум: {maxVal} на позиції ({maxRow},{maxCol})");

            // Визначення суми між ними (включно чи виключно? зазвичай між, тобто не включаючи самі)
            // Обходимо всі елементи, які знаходяться між цими позиціями в порядку обходу (рядок за рядком)
            // Або можна обійти весь масив і додавати ті, що знаходяться після мін і до макс (залежить від порядку).
            // Умова не уточнює порядок, тому візьмемо суму елементів, розташованих між мінімумом і максимумом при обході зліва направо, зверху вниз.
            // Знайдемо лінійний індекс мін і макс.
            int minIndex = minRow * size + minCol;
            int maxIndex = maxRow * size + maxCol;
            int start = Math.Min(minIndex, maxIndex);
            int end = Math.Max(minIndex, maxIndex);

            int sumBetween = 0;
            for (int idx = start + 1; idx < end; idx++)
            {
                int row = idx / size;
                int col = idx % size;
                sumBetween += matrix[row, col];
            }

            Console.WriteLine($"Сума елементів між мінімальним і максимальним (не включаючи їх): {sumBetween}");
        }

        // ------------------------------------------------------------
        // Завдання 3 – Шифр Цезаря (зсув вправо)
        // ------------------------------------------------------------
        static void Task3()
        {
            Console.Write("Введіть рядок для шифрування: ");
            string input = Console.ReadLine();
            Console.Write("Введіть зсув (ціле число): ");
            if (!int.TryParse(Console.ReadLine(), out int shift))
            {
                Console.WriteLine("Невірний зсув.");
                return;
            }

            string encrypted = CaesarCipher(input, shift);
            string decrypted = CaesarCipher(encrypted, -shift);

            Console.WriteLine($"Зашифрований рядок: {encrypted}");
            Console.WriteLine($"Розшифрований рядок: {decrypted}");
        }

        static string CaesarCipher(string text, int shift)
        {
            StringBuilder result = new StringBuilder();
            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    char baseChar = char.IsUpper(c) ? 'A' : 'a';
                    int offset = (c - baseChar + shift) % 26;
                    if (offset < 0) offset += 26;
                    result.Append((char)(baseChar + offset));
                }
                else
                {
                    result.Append(c);
                }
            }
            return result.ToString();
        }

        // ------------------------------------------------------------
        // Завдання 4 – Операції з матрицями
        // ------------------------------------------------------------
        static void Task4()
        {
            Console.WriteLine("Операції з матрицями:");
            Console.WriteLine("Введіть розміри першої матриці (рядки та стовпці):");
            int rows1, cols1, rows2, cols2;
            Console.Write("рядки1: ");
            while (!int.TryParse(Console.ReadLine(), out rows1) || rows1 <= 0) Console.Write("Введіть додатне число: ");
            Console.Write("стовпці1: ");
            while (!int.TryParse(Console.ReadLine(), out cols1) || cols1 <= 0) Console.Write("Введіть додатне число: ");

            double[,] matrix1 = new double[rows1, cols1];
            Console.WriteLine("Заповніть першу матрицю (кожен рядок через пробіл):");
            ReadMatrix(matrix1);

            Console.WriteLine("Оберіть операцію:");
            Console.WriteLine("1 – Множення матриці на число");
            Console.WriteLine("2 – Додавання матриць (потрібна матриця тих самих розмірів)");
            Console.WriteLine("3 – Добуток матриць (стовпці1 = рядки2)");
            string op = Console.ReadLine();

            if (op == "1")
            {
                Console.Write("Введіть число: ");
                if (double.TryParse(Console.ReadLine(), out double scalar))
                {
                    var result = MultiplyMatrixByScalar(matrix1, scalar);
                    Console.WriteLine("Результат множення:");
                    PrintMatrix(result);
                }
                else Console.WriteLine("Невірне число.");
            }
            else if (op == "2")
            {
                Console.WriteLine("Введіть розміри другої матриці (повинні збігатися з першою):");
                rows2 = rows1; cols2 = cols1;
                double[,] matrix2 = new double[rows2, cols2];
                Console.WriteLine("Заповніть другу матрицю:");
                ReadMatrix(matrix2);
                var result = AddMatrices(matrix1, matrix2);
                Console.WriteLine("Результат додавання:");
                PrintMatrix(result);
            }
            else if (op == "3")
            {
                Console.Write("Введіть кількість рядків другої матриці (повинна дорівнювати стовпцям першої): ");
                while (!int.TryParse(Console.ReadLine(), out rows2) || rows2 != cols1)
                {
                    Console.Write($"Помилка: потрібно ввести {cols1}: ");
                }
                Console.Write("Введіть кількість стовпців другої матриці: ");
                while (!int.TryParse(Console.ReadLine(), out cols2) || cols2 <= 0)
                {
                    Console.Write("Введіть додатне число: ");
                }
                double[,] matrix2 = new double[rows2, cols2];
                Console.WriteLine("Заповніть другу матрицю:");
                ReadMatrix(matrix2);
                var result = MultiplyMatrices(matrix1, matrix2);
                Console.WriteLine("Результат добутку:");
                PrintMatrix(result);
            }
            else
            {
                Console.WriteLine("Невідома операція.");
            }
        }

        static void ReadMatrix(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                Console.Write($"Рядок {i + 1} (введіть {cols} чисел через пробіл): ");
                string[] parts = Console.ReadLine().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != cols)
                {
                    Console.WriteLine("Невірна кількість чисел, спробуйте ще.");
                    i--;
                    continue;
                }
                for (int j = 0; j < cols; j++)
                {
                    if (!double.TryParse(parts[j], out matrix[i, j]))
                    {
                        Console.WriteLine("Невірне число, спробуйте рядок заново.");
                        i--;
                        break;
                    }
                }
            }
        }

        static void PrintMatrix(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    Console.Write($"{matrix[i, j],8:F2}");
                Console.WriteLine();
            }
        }

        static double[,] MultiplyMatrixByScalar(double[,] matrix, double scalar)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            double[,] result = new double[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = matrix[i, j] * scalar;
            return result;
        }

        static double[,] AddMatrices(double[,] a, double[,] b)
        {
            int rows = a.GetLength(0);
            int cols = a.GetLength(1);
            if (rows != b.GetLength(0) || cols != b.GetLength(1))
                throw new ArgumentException("Розміри матриць не збігаються");
            double[,] result = new double[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = a[i, j] + b[i, j];
            return result;
        }

        static double[,] MultiplyMatrices(double[,] a, double[,] b)
        {
            int rowsA = a.GetLength(0);
            int colsA = a.GetLength(1);
            int rowsB = b.GetLength(0);
            int colsB = b.GetLength(1);
            if (colsA != rowsB)
                throw new ArgumentException("Кількість стовпців першої матриці не дорівнює кількості рядків другої");
            double[,] result = new double[rowsA, colsB];
            for (int i = 0; i < rowsA; i++)
                for (int j = 0; j < colsB; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < colsA; k++)
                        sum += a[i, k] * b[k, j];
                    result[i, j] = sum;
                }
            return result;
        }

        // ------------------------------------------------------------
        // Завдання 5 – Обчислення виразу з + та -
        // ------------------------------------------------------------
        static void Task5()
        {
            Console.Write("Введіть арифметичний вираз (тільки + та -, наприклад 12+34-5+6): ");
            string expr = Console.ReadLine();
            try
            {
                double result = EvaluateExpression(expr);
                Console.WriteLine($"Результат: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }

        static double EvaluateExpression(string expr)
        {
            // Видаляємо пробіли
            expr = expr.Replace(" ", "");
            if (string.IsNullOrEmpty(expr)) throw new ArgumentException("Порожній вираз");

            double result = 0;
            double current = 0;
            char op = '+';
            int i = 0;
            while (i < expr.Length)
            {
                // Зчитуємо число
                int start = i;
                while (i < expr.Length && (char.IsDigit(expr[i]) || expr[i] == '.'))
                    i++;
                if (start == i) throw new FormatException("Очікувалося число");
                double number = double.Parse(expr.Substring(start, i - start));

                if (op == '+')
                    result += number;
                else if (op == '-')
                    result -= number;

                // Зчитуємо наступний оператор, якщо є
                if (i < expr.Length)
                {
                    op = expr[i];
                    i++;
                    if (op != '+' && op != '-')
                        throw new FormatException("Недопустимий оператор");
                }
            }
            return result;
        }

        // ------------------------------------------------------------
        // Завдання 6 – Зміна регістру першої літери кожного речення
        // ------------------------------------------------------------
        static void Task6()
        {
            Console.WriteLine("Введіть текст (речення розділяються крапкою, знаком питання чи оклику):");
            string text = Console.ReadLine();
            string result = CapitalizeSentences(text);
            Console.WriteLine("Результат:");
            Console.WriteLine(result);
        }

        static string CapitalizeSentences(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            StringBuilder sb = new StringBuilder();
            bool newSentence = true;
            foreach (char c in text)
            {
                if (newSentence && char.IsLetter(c))
                {
                    sb.Append(char.ToUpper(c));
                    newSentence = false;
                }
                else
                {
                    sb.Append(c);
                }
                // Кінець речення – крапка, знак питання, оклику, а також три крапки? але спростимо:
                if (c == '.' || c == '?' || c == '!')
                    newSentence = true;
                else if (c != ' ' && c != '\t' && c != '\n')
                    newSentence = false; // якщо не пробіл і не розділовий знак, то всередині речення
            }
            return sb.ToString();
        }

        // ------------------------------------------------------------
        // Завдання 7 – Заміна неприпустимих слів на *** та статистика
        // ------------------------------------------------------------
        static void Task7()
        {
            string text = @"To be, or not to be, that is the question,
Whether 'tis nobler in the mind to suffer
The slings and arrows of outrageous fortune,
Or to take arms against a sea of troubles,
And by opposing end them? To die: to sleep;
No more; and by a sleep to say we end
The heart-ache and the thousand natural shocks
That flesh is heir to, 'tis a consummation
Devoutly to be wish'd. To die, to sleep";

            Console.WriteLine("Оригінальний текст:");
            Console.WriteLine(text);

            Console.Write("\nВведіть неприпустиме слово (наприклад, die): ");
            string forbidden = Console.ReadLine();
            if (string.IsNullOrEmpty(forbidden))
            {
                Console.WriteLine("Слово не введено.");
                return;
            }

            // Замінюємо слова, враховуючи межі слова (регулярний вираз)
            // Але щоб не зачепити частини слів, використовуємо \b
            string pattern = $@"\b{Regex.Escape(forbidden)}\b";
            var matches = Regex.Matches(text, pattern, RegexOptions.IgnoreCase);
            int count = matches.Count;
            string replaced = Regex.Replace(text, pattern, "***", RegexOptions.IgnoreCase);

            Console.WriteLine("\nРезультат заміни:");
            Console.WriteLine(replaced);
            Console.WriteLine($"\nСтатистика: {count} замін слова '{forbidden}'.");
        }

        // ------------------------------------------------------------
        // Завдання 8 – Шифр Цезаря через командний рядок (args)
        // ------------------------------------------------------------
        static void Task8(string[] args)
        {
            // args[0] – рядок, args[1] – зсув (int)
            string text = args[0];
            if (!int.TryParse(args[1], out int shift))
            {
                Console.WriteLine("Другий аргумент має бути цілим числом (зсув).");
                return;
            }
            string encrypted = CaesarCipher(text, shift);
            Console.WriteLine($"Зашифрований рядок: {encrypted}");
        }

        // ------------------------------------------------------------
        // Завдання 9 – Множення двовимірного масиву на число (args)
        // ------------------------------------------------------------
        static void Task9(string[] args)
        {
            // args[0] – кількість рядків, args[1] – кількість стовпців, args[2] – множник (double)
            if (!int.TryParse(args[0], out int rows) || rows <= 0 ||
                !int.TryParse(args[1], out int cols) || cols <= 0 ||
                !double.TryParse(args[2], out double multiplier))
            {
                Console.WriteLine("Аргументи мають бути: <рядки> <стовпці> <множник> (числа).");
                return;
            }

            Random rand = new Random();
            double[,] matrix = new double[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    matrix[i, j] = rand.NextDouble() * 100; // випадкові від 0 до 100

            Console.WriteLine("Згенерована матриця:");
            PrintMatrix(matrix);

            var result = MultiplyMatrixByScalar(matrix, multiplier);
            Console.WriteLine($"\nРезультат множення на {multiplier}:");
            PrintMatrix(result);
        }
    }
}
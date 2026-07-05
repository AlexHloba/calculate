


class Program
{
    static void Main(string[] args)
    {
     
        string userChoice = "";
        do
        {
            Console.Clear();
            Console.WriteLine("***КАЛЬКУЛЯТОР***");
            Console.WriteLine("1. Сложение");
            Console.WriteLine("2. Вычитание");
            Console.WriteLine("3. Умножение");
            Console.WriteLine("4. Деление");
            Console.WriteLine("5. Процент от числа");
            Console.WriteLine("6. Квадратный корень");
            Console.WriteLine("7. Выход");
            Console.Write("Ваш выбор: ");
            userChoice = Console.ReadLine();

            if (userChoice == "1")
            {
                Console.Write("Введите первое число: ");
                double a = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите второе число: ");
                double b = Convert.ToDouble(Console.ReadLine());
                double result = a + b;
                Console.WriteLine($"Результат: {a} + {b} = {result}");
            }
            else if (userChoice == "2")
            {
                Console.Write("Введите первое число: ");
                double a = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите второе число: ");
                double b = Convert.ToDouble(Console.ReadLine());
                double result = a - b;
                Console.WriteLine($"Результат: {a} - {b} = {result}");
            }
            else if (userChoice == "3")
            {
                Console.Write("Введите первое число: ");
                double a = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите второе число: ");
                double b = Convert.ToDouble(Console.ReadLine());
                double result = a * b;
                Console.WriteLine($"Результат: {a} * {b} = {result}");
            }
            else if (userChoice == "4")
            {
                Console.Write("Введите делимое: ");
                double a = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите делитель: ");
                double b = Convert.ToDouble(Console.ReadLine());
                if (b != 0)
                {
                    double result = a / b;
                    Console.WriteLine($"Результат: {a} / {b} = {result}");
                }
                else
                {
                    Console.WriteLine("Ошибка: деление на ноль невозможно.");
                }
            }
            else if (userChoice == "5")
            {
                Console.Write("Введите число: ");
                double number = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите процент: ");
                double percent = Convert.ToDouble(Console.ReadLine());
                double result = (percent * number) / 100.0;
                Console.WriteLine($"{percent}% от {number} = {result}");
            }
            else if (userChoice == "6")
            {
                Console.Write("Введите число: ");
                double number = Convert.ToDouble(Console.ReadLine());
                if (number >= 0)
                {
                    double result = Math.Sqrt(number);
                    Console.WriteLine($"Квадратный корень из {number} = {result}");
                }
                else
                {
                    Console.WriteLine("Ошибка: нельзя извлечь корень из отрицательного числа.");
                }
            }
            else if (userChoice == "7")
            {
                Console.WriteLine("До свидания!");
                break;
            }
            else
            {
                Console.WriteLine("Неверный выбор, попробуйте снова.");
            }

            if (userChoice != "7")
            {
                Console.Write("\nПродолжить? (y/n): ");
                string answer = Console.ReadLine();
                if (answer.ToLower() != "y" && answer.ToLower() != "yes" && answer.ToLower() != "да")
                {
                    Console.WriteLine("Работа завершена.");
                    break;
                }
            }

        } while (true);
    }
}
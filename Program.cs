System.Console.WriteLine("Введи первое число");
int a = Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine("Введи второе число");
int b = Convert.ToInt32(Console.ReadLine());

System.Console.WriteLine("Выбери операцию: - + * /");
char c = Convert.ToChar(Console.ReadLine()!);

double res = c == '+' ? a + b : c == '-' ? a - b : c == '*' ? a * b : c == '/' ? a / b : 0;

System.Console.WriteLine($"Результат {a} {c} {b} = {res}");
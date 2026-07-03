using ConsoleBasics;

while (true)
{
    Console.Clear();
    Console.WriteLine("===== CONSOLE BASICS =====");
    Console.WriteLine("1. Ngày 1");
    Console.WriteLine("2. Ngày 2");
    Console.WriteLine("3. Ngày 3");
    Console.WriteLine("5. Ngày 5");
    Console.WriteLine("0. Thoát");

    Console.Write("Chọn: ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Lựa chọn không hợp lệ!");
        Console.ReadKey();
        continue;
    }

    switch (choice)
    {
        case 1:
            Day01.Menu();
            break;

        case 2:
            Day02.Menu();
            break;

        case 3:
            Day03.Menu();
            break;
        case 5:
            Day05.Menu();
            break;

        case 0:
            return;

        default:
            Console.WriteLine("Lựa chọn không hợp lệ!");
            Console.ReadKey();
            break;
    }
}
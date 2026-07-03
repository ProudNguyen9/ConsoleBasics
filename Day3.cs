namespace ConsoleBasics;

public static class Day03
{
    public static void Menu()
    {
        while (true)
        {
             Console.Clear();
            Console.WriteLine("===== Day3 =====");
            Console.WriteLine("1. Nhập n số nguyên, tính tổng, trung bình, số lớn nhất");
            Console.WriteLine("2. In bảng cửu chương");
            Console.WriteLine("3. Menu quản lý tên");
            Console.WriteLine("0. Quay lại");

            Console.Write("Chọn: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Lựa chọn không hợp lệ!");
                Console.WriteLine("Nhấn phím bất kỳ để tiếp tục...");
                Console.ReadKey();
                continue;
            }

            switch (choice)
            {
                case 1:
                    Bai1();
                    break;

                case 2:
                    Bai2();
                    break;

                case 3:
                    Bai3();
                    break;

                case 0:
                    return;

                default:
                    Console.WriteLine("Lựa chọn không hợp lệ!");
                    break;
            }

            Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
            Console.ReadKey();
        }
    }

    public static void Bai1()
    {


        Console.Write("Nhập số lượng phần tử n: ");

        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
        {
            Console.WriteLine("n phải lớn hơn 0!");
            return;
        }

        int sum = 0;
        int max = 0;

        for (int i = 1; i <= n; i++)
        {
            Console.Write($"Nhập số thứ {i}: ");

            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Dữ liệu không hợp lệ!");
                i--;
                continue;
            }

            sum += number;

            if (i == 1)
            {
                max = number;
            }
            else if (number > max)
            {
                max = number;
            }
        }

        double average = (double)sum / n;

        Console.WriteLine($"Tổng: {sum}");
        Console.WriteLine($"Trung bình: {average:F2}");
        Console.WriteLine($"Số lớn nhất: {max}");
    }

    public static void Bai2()
    {
        Console.Write("Nhập bảng cửu chương số: ");

        if (!int.TryParse(Console.ReadLine(), out int n) && n > 0 && n < 10)
        {
            Console.WriteLine("n phải lớn hơn 0 và nhỏ hơn 10 !");
            return;
        }
        Console.WriteLine($"Bảng cửu chương {n}");
        for (int i = 1; i < 10; i++)
        {
            Console.WriteLine($"{n} x {i} = {n * i}");
        }
    }

    public static void Bai3()
    {
        List<string> names = new List<string>();
        while (true)
        {
            Console.WriteLine("1. Thêm tên");
            Console.WriteLine("2. Xem danh sách");
            Console.WriteLine("3. Tìm tên");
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
                    Console.Write("Nhập tên: ");
                    string ? name = Console.ReadLine();
                    names.Add(name);
                    Console.WriteLine("Đã thêm!");
                    break;

                case 2:
                    if (names.Count == 0)
                    {
                        Console.WriteLine("Danh sách trống.");
                    }
                    else
                    {
                        Console.WriteLine("Danh sách tên:");

                        foreach (string item in names)
                        {
                            Console.WriteLine(item);
                        }
                    }
                    break;

                case 3:
                    Console.Write("Nhập tên cần tìm: ");
                    string ? keyword = Console.ReadLine();

                    if (names.Contains(keyword))
                    {
                        Console.WriteLine("Đã tìm thấy.");
                    }
                    else
                    {
                        Console.WriteLine("Không tìm thấy.");
                    }
                    break;

                case 0:
                    return;

                default:
                    Console.WriteLine("Lựa chọn không hợp lệ!");
                    break;
            }

            Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
            Console.ReadKey();
        }
    }
}
using System.Security.Cryptography.X509Certificates;

namespace ConsoleBasics;

public static class Day04
{
    static List<string> names = new List<string>();
    public static void Menu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== Day4 =====");
            Console.WriteLine("1. Quản lý danh sách sinh viên bằng List<string>");
            Console.WriteLine("2. Tìm kiếm sinh viên không phân biệt hoa/thường");
            Console.WriteLine("0. Quay lại");

            Console.Write("Chọn: ");

            if (!int.TryParse(Console.ReadLine(), out int luaChon))
            {
                Console.WriteLine("Lựa chọn không hợp lệ!");
                Console.ReadKey();
                continue;
            }

            switch (luaChon)
            {
                case 0:
                    return;

                case 1:
                    Bai1();
                    break;

                case 2:
                Timkiem();
                    break;


                default:
                    Console.WriteLine("Lựa chọn không hợp lệ.");
                    break;
            }

            Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
            Console.ReadKey();
        }
    }

    public static void Bai1()
    {

        while (true)
        {
            Console.Clear();
            Console.WriteLine("1. Thêm sinh viên");
            Console.WriteLine("2. Xem danh sách");
            Console.WriteLine("3. Xóa sinh viên");
            Console.WriteLine("4. Đếm số sinh viên");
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
                    ThemSinhVien();
                    break;

                case 2:
                    XemDanhSach();
                    break;

                case 3:
                    XoaSinhVien();
                    break;

                case 4:
                    DemSinhVien();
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
    public static void Timkiem()
    {

        Console.Write("Nhập tên: ");
        string? name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Tên không hợp lệ!");
            return;
        }
        name = name.Trim().ToLower();

        foreach (string item in names)
        {
            if (item.ToLower() == name)
            {
                Console.WriteLine("Đã tìm thấy.");
                return;
            }
        }

        Console.WriteLine("Không tìm thấy.");
    }
    public static void ThemSinhVien()
    {
        Console.Write("Nhập tên: ");
        string? name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Tên không hợp lệ!");
            return;
        }

        names.Add(name.Trim());

        Console.WriteLine("Đã thêm thành công.");
    }
    public static void XoaSinhVien()
    {
        Console.Write("Nhập tên cần xóa: ");
        string? name = Console.ReadLine();

        if (names.Remove(name))
        {
            Console.WriteLine("Đã xóa.");
        }
        else
        {
            Console.WriteLine("Không tìm thấy.");
        }
    }
    public static void XemDanhSach()
    {
        if (names.Count == 0)
        {
            Console.WriteLine("Danh sách trống.");
            return;
        }

        Console.WriteLine("Danh sách sinh viên:");

        foreach (string item in names)
        {
            Console.WriteLine(item);
        }
    }
    public static void DemSinhVien()
    {
        Console.WriteLine($"Có {names.Count} sinh viên.");
    }
}

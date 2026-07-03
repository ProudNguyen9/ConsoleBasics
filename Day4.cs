
namespace ConsoleBasics;

public class Student
{
    public string Name { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
public static class Day04
{
    static List<Student> students = new();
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

        foreach (Student item in students)
        {
            if (item.Name.ToLower() == name)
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

        Console.Write("Nhập mật khẩu: ");
        string ? password = Console.ReadLine();

        if (!KiemTraMatKhau(password))
        {
            Console.WriteLine("Mật khẩu phải có ít nhất 8 ký tự và có 1 chữ hoa.");
            return;
        }

        students.Add(new Student
        {
            Name = name.Trim(),
            Password = password!,
            CreatedAt = DateTime.Now
        });

        Console.WriteLine("Đã thêm sinh viên.");
    }
    public static bool KiemTraMatKhau(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            return false;
        }

        if (password.Length < 8)
        {
            return false;
        }

        foreach (char c in password)
        {
            if (char.IsUpper(c))
            {
                return true;
            }
        }

        return false;
    }
    public static void XoaSinhVien()
    {
        Console.Write("Nhập tên cần xóa: ");
        string? name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Tên không hợp lệ!");
            return;
        }

        for (int i = 0; i < students.Count; i++)
        {
            if (students[i].Name.Equals(name.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                students.RemoveAt(i);
                Console.WriteLine("Đã xóa.");
                return;
            }
        }

        Console.WriteLine("Không tìm thấy.");
    }
    public static void XemDanhSach()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("Danh sách trống.");
            return;
        }

        Console.WriteLine("Danh sách sinh viên:");

        foreach (Student item in students)
        {
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine($"Tên       : {item.Name}");
            Console.WriteLine($"Mật khẩu  : {item.Password}");
            Console.WriteLine($"Ngày tạo  : {item.CreatedAt:dd/MM/yyyy HH:mm:ss}");
        }
    }
    public static void DemSinhVien()
    {
        Console.WriteLine($"Có {students.Count} sinh viên.");
    }
}

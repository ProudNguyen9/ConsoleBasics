namespace ConsoleBasics;

public static class Day01
{
    public static void Menu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== DAY 01 =====");
            Console.WriteLine("1. In thông tin cá nhân");
            Console.WriteLine("2. Tính tiền sản phẩm");
            Console.WriteLine("3. Tính tuổi");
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
                    Bai2();
                    break;

                case 3:
                    Bai3();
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
        Console.WriteLine("Họ tên: Nguyễn Hữu Hào");
        Console.WriteLine("Lớp: Học viên Be");
    }

    public static void Bai2()
    {
        Console.Write("Nhập sản phẩm: ");
        string tenSanPham = Console.ReadLine() ?? "";

        int soLuong;
        while (true)
        {
            Console.Write("Nhập số lượng: ");

            if (int.TryParse(Console.ReadLine(), out soLuong) && soLuong > 0)
                break;

            Console.WriteLine("Số lượng không hợp lệ.");
        }

        decimal donGia;
        while (true)
        {
            Console.Write("Nhập đơn giá: ");

            if (decimal.TryParse(Console.ReadLine(), out donGia) && donGia > 0)
                break;

            Console.WriteLine("Đơn giá không hợp lệ.");
        }

        decimal tongTien = soLuong * donGia;

        Console.WriteLine($"Tên sản phẩm: {tenSanPham}");
        Console.WriteLine($"Số lượng: {soLuong}");
        Console.WriteLine($"Đơn giá: {donGia:N0}");
        Console.WriteLine($"Tổng tiền: {tongTien:N0}");
    }

    public static void Bai3()
    {
        int namSinh;

        while (true)
        {
            Console.Write("Nhập năm sinh: ");

            if (int.TryParse(Console.ReadLine(), out namSinh)
                && namSinh >= 1900
                && namSinh <= DateTime.Now.Year)
                break;

            Console.WriteLine("Năm sinh không hợp lệ.");
        }

        int tuoi = DateTime.Now.Year - namSinh;

        Console.WriteLine($"Tuổi gần đúng: {tuoi}");
    }
}
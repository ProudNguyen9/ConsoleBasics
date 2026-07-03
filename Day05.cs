namespace ConsoleBasics;

public static class Day05
{
    public static void Menu()
    {
        while (true)
        {
            Console.WriteLine("1. App tính hóa đơn có giảm giá theo loại khách hàng");
            Console.WriteLine("2. App quản lý sinh viên bằng List gồm thêm, xem, tìm, xóa.");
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
        decimal tongTien;
        Console.WriteLine("App tính hóa đơn giảm giá ");
        Console.WriteLine("Vui lòng nhập số tiền hóa đơn của bạn ");
        while (true)
        {
            Console.Write("Nhập tổng tiền: ");

            if (decimal.TryParse(Console.ReadLine(), out tongTien) && tongTien >= 0)
                break;

            Console.WriteLine("Dữ liệu không hợp lệ!");
        }
        Console.WriteLine("\n===== Loại khách hàng =====");
        Console.WriteLine("1. Thường");
        Console.WriteLine("2. Bạc");
        Console.WriteLine("3. Vàng");
        Console.WriteLine("4. Kim cương");
        int loai;

        while (true)
        {
            Console.Write("Chọn loại khách hàng: ");

            if (int.TryParse(Console.ReadLine(), out loai) &&
                loai >= 1 && loai <= 4)
                break;

            Console.WriteLine("Lựa chọn không hợp lệ!");
        }

        decimal giamGia = 0;

        switch (loai)
        {
            case 1:
                giamGia = 0m;
                break;

            case 2:
                giamGia = 0.05m;
                break;

            case 3:
                giamGia = 0.10m;
                break;

            case 4:
                giamGia = 0.20m;
                break;
        }

        decimal tienGiam = tongTien * giamGia;
        decimal thanhToan = tongTien - tienGiam;

        Console.WriteLine($"\nGiảm giá: {giamGia:P0}");
        Console.WriteLine($"Tiền giảm: {tienGiam:N0}");
        Console.WriteLine($"Thanh toán: {thanhToan:N0}");


    }

    public static void Bai2()
    {

    }


}
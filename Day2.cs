 namespace ConsoleBasics;

public static class Day02
{
    public static void Menu()
    {
        while (true)
        {
             Console.Clear();
            Console.WriteLine("===== Day2 =====");
            Console.WriteLine("1. Tính điểm trung bình và xếp loại");
            Console.WriteLine("2. Tính tiền hóa đơn có giảm giá");
            Console.WriteLine("3. Chọn loại khách hàng");
            Console.WriteLine("0. Quay lại");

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
        double toan = NhapDiem("Toán");
        double ly = NhapDiem("Lý");
        double hoa = NhapDiem("Hóa");

        double diemTB = (toan + ly + hoa) / 3;

        Console.WriteLine($"\nĐiểm trung bình: {diemTB:F2}");

        if (diemTB >= 8)
            Console.WriteLine("Xếp loại: Giỏi");
        else if (diemTB >= 6.5)
            Console.WriteLine("Xếp loại: Khá");
        else if (diemTB >= 5)
            Console.WriteLine("Xếp loại: Trung bình");
        else
            Console.WriteLine("Xếp loại: Yếu");
    }

    public static void Bai2()
    {
        decimal tongTien;

        while (true)
        {
            Console.Write("Nhập tổng tiền: ");

            if (decimal.TryParse(Console.ReadLine(), out tongTien) && tongTien >= 0)
                break;

            Console.WriteLine("Dữ liệu không hợp lệ!");
        }

        decimal giamGia = 0;

        if (tongTien >= 10000000)
            giamGia = 0.15m;
        else if (tongTien >= 5000000)
            giamGia = 0.10m;
        else if (tongTien >= 2000000)
            giamGia = 0.05m;

        decimal tienGiam = tongTien * giamGia;
        decimal thanhToan = tongTien - tienGiam;

        Console.WriteLine($"\nGiảm giá: {giamGia:P0}");
        Console.WriteLine($"Tiền giảm: {tienGiam:N0}");
        Console.WriteLine($"Thanh toán: {thanhToan:N0}");
    }

    public static void Bai3()
    {
        decimal tongTien;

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

    private static double NhapDiem(string mon)
    {
        double diem;

        while (true)
        {
            Console.Write($"Nhập điểm {mon}: ");

            if (double.TryParse(Console.ReadLine(), out diem)
                && diem >= 0
                && diem <= 10)
            {
                return diem;
            }

            Console.WriteLine("Điểm phải từ 0 đến 10.");
        }
    }
}
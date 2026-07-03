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
    List<Student> students = new List<Student> () ; 
    while (true)
    {
        Console.Clear();
        Console.WriteLine("===== QUẢN LÝ SINH VIÊN =====");
        Console.WriteLine("1. Thêm sinh viên");
        Console.WriteLine("2. Xem danh sách");
        Console.WriteLine("3. Tìm sinh viên");
        Console.WriteLine("4. Xóa sinh viên");
        Console.WriteLine("5. Thống kê số lượng");
        Console.WriteLine("6. Thống kê học lực");
        Console.WriteLine("0. Quay lại");

        int choice;

        while (true)
        {
            Console.Write("Chọn: ");
            if (int.TryParse(Console.ReadLine(), out choice) &&
                choice >= 0 && choice <= 6)
                break;

            Console.WriteLine("Lựa chọn không hợp lệ!");
        }

        switch (choice)
        {
            case 1:
                Console.Write("Tên: ");
                string name = Console.ReadLine();

                int age;
                while (true)
                {
                    Console.Write("Tuổi: ");
                    if (int.TryParse(Console.ReadLine(), out age) && age > 0)
                        break;

                    Console.WriteLine("Tuổi không hợp lệ!");
                }

                double math;
                while (true)
                {
                    Console.Write("Điểm Toán: ");
                    if (double.TryParse(Console.ReadLine(), out math) &&
                        math >= 0 && math <= 10)
                        break;

                    Console.WriteLine("Điểm phải từ 0 đến 10!");
                }

                double physics;
                while (true)
                {
                    Console.Write("Điểm Lý: ");
                    if (double.TryParse(Console.ReadLine(), out physics) &&
                        physics >= 0 && physics <= 10)
                        break;

                    Console.WriteLine("Điểm phải từ 0 đến 10!");
                }

                double chemistry;
                while (true)
                {
                    Console.Write("Điểm Hóa: ");
                    if (double.TryParse(Console.ReadLine(), out chemistry) &&
                        chemistry >= 0 && chemistry <= 10)
                        break;

                    Console.WriteLine("Điểm phải từ 0 đến 10!");
                }

                students.Add(new Student(name, age, math, physics, chemistry));

                Console.WriteLine("Thêm thành công!");
                break;

            case 2:

                if (students.Count == 0)
                {
                    Console.WriteLine("Danh sách trống!");
                    break;
                }

                foreach (Student s in students)
                {
                   Console.WriteLine(s.ToString());
                }

                break;

            case 3:

                Console.Write("Nhập tên cần tìm: ");
                string findName = Console.ReadLine();

                Student ? student = students.Find(s =>
                    s.Name.Equals(findName, StringComparison.OrdinalIgnoreCase));

                if (student != null)
                {
                    Console.WriteLine($"Tên: {student.Name}");
                    Console.WriteLine($"Tuổi: {student.Age}");
                    Console.WriteLine($"ĐTB: {student.Average():F2}");
                    Console.WriteLine($"Học lực: {student.Rank()}");
                }
                else
                {
                    Console.WriteLine("Không tìm thấy sinh viên.");
                }

                break;

            case 4:

                Console.Write("Nhập tên cần xóa: ");
                string deleteName = Console.ReadLine();

                Student ? removeStudent = students.Find(s =>
                    s.Name.Equals(deleteName, StringComparison.OrdinalIgnoreCase));

                if (removeStudent != null)
                {
                    students.Remove(removeStudent);
                    Console.WriteLine("Xóa thành công!");
                }
                else
                {
                    Console.WriteLine("Không tìm thấy sinh viên.");
                }

                break;

            case 5:

                Console.WriteLine($"Tổng số sinh viên: {students.Count}");

                break;

            case 6:

                int gioi = 0;
                int kha = 0;
                int trungBinh = 0;
                int yeu = 0;

                foreach (Student s in students)
                {
                    switch (s.Rank())
                    {
                        case "Giỏi":
                            gioi++;
                            break;

                        case "Khá":
                            kha++;
                            break;

                        case "Trung bình":
                            trungBinh++;
                            break;

                        default:
                            yeu++;
                            break;
                    }
                }

                Console.WriteLine($"Giỏi: {gioi}");
                Console.WriteLine($"Khá: {kha}");
                Console.WriteLine($"Trung bình: {trungBinh}");
                Console.WriteLine($"Yếu: {yeu}");

                break;

            case 0:
                return;
        }

        Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
        Console.ReadKey();
    }
}

}
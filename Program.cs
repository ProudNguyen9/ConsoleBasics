// See https://aka.ms/new-console-template for more information
using System.Runtime.CompilerServices;
while (true)
{
    Console.WriteLine("Vui lòng chọn bài để chạy");
    Console.WriteLine("Bài 1 In thông tin cá nhân và thông tin lớp học ra màn hình.");
    Console.WriteLine("Bài 2 Nhập tên sản phẩm, số lượng, đơn giá; tính tổng tiền");
    Console.WriteLine("Bài 3 Nhập năm sinh, tính tuổi gần đúng, xử lý nhập sai cơ bản bằng TryParse.");
    Console.WriteLine("Nhấn 0 để thoát ");
    int luachon = int.Parse(Console.ReadLine());
    switch (luachon)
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
    void Bai1()
    {
        Console.WriteLine("Họ tên :Nguyễn Hữu Hào \n Lớp :Học viên Be ");
    }
    void Bai2()
    {
        Console.WriteLine(" Nhập sản phẩm :  ");
        string tensanpham = Console.ReadLine() ?? "";
        int soluong;
        while (true)
        {
            Console.Write("Nhập số lượng : ");

            if (int.TryParse(Console.ReadLine(), out soluong))
            {
                break;
            }
            Console.WriteLine("Số lượng không hợp lệ ");
        }
        decimal dongia ;
        while (true)
        {
             Console.WriteLine(" Nhập  đơn giá :  ");

            if (decimal.TryParse(Console.ReadLine(), out dongia))
            {
                break;
            }
            Console.WriteLine("Đơn giá không hợp lệ ");
        }
        decimal tongtien = soluong * dongia;
        Console.WriteLine($"Tên sản phẩm: {tensanpham}");
        Console.WriteLine($"Số lượng: {soluong}");
        Console.WriteLine($"Đơn giá: {dongia}");
        Console.WriteLine($"Tổng tiền: {tongtien}");

    }
    void Bai3()
    {
        int namsinh;

        while (true)
        {
            Console.Write("Nhập năm sinh: ");

            if (int.TryParse(Console.ReadLine(), out namsinh) && namsinh >= 1900
            && namsinh <= DateTime.Now.Year)
            {
                break;
            }

            Console.WriteLine("Năm sinh không hợp lệ");
        }

        int tuoi = DateTime.Now.Year - namsinh;

        Console.WriteLine($"Tuổi gần đúng: {tuoi}");
    }



}
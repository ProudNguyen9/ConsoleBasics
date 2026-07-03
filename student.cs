public class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double Math { get; set; }
    public double Physics { get; set; }
    public double Chemistry { get; set; }

    public Student()
    {
    }

    public Student(string name, int age, double math, double physics, double chemistry)
    {
        Name = name;
        Age = age;
        Math = math;
        Physics = physics;
        Chemistry = chemistry;
    }

    // Tính điểm trung bình
    public double Average()
    {
        return (Math + Physics + Chemistry) / 3;
    }

    // Xếp loại học lực
    public string Rank()
    {
        double avg = Average();

        if (avg >= 8)
            return "Giỏi";
        if (avg >= 6.5)
            return "Khá";
        if (avg >= 5)
            return "Trung bình";

        return "Yếu";
    }

    public override string ToString()
    {
        return $"Tên: {Name} | Tuổi: {Age} | Toán: {Math} | Lý: {Physics} | Hóa: {Chemistry} | ĐTB: {Average():0.00} | Học lực: {Rank()}";
    }
}
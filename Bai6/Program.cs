using Bai6;

class Program
{
    static void Main(string[] args)
    {

        Console.Write("Lap luong co ban: ");
        double basic = double.Parse(Console.ReadLine());
        Employee.SetBasicSalary(basic);

        Console.Write("Nhap so luong nhan vien: ");
        int n = int.Parse(Console.ReadLine());

        Employee[] employees = new Employee[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\nNhap thong tin nhan vien thu {i + 1}: ");
            employees[i] = new Employee();
            employees[i].nhap();
        }

        Console.WriteLine("\n===== DANH SACH NHAN VIEN =====");
        foreach (Employee emp in employees)
        {
            emp.xuat();
        }

    }
}
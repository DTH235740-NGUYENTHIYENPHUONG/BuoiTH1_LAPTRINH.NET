using Bai7;

public class Program
{
    public static void Main(string[] args)
    {
        TamGiac tg1 = new TamGiac();   
        TamGiac tg2 = new TamGiac(3, 4, 5);
        TamGiac tg3 = new TamGiac(5, 6, 5);

        Console.WriteLine("Thong tin tam giac 1 la: ");
        tg1.HienThi();

        Console.WriteLine("Thong tin tam giac 2 la: ");
        tg2.HienThi();

        Console.WriteLine("Thong tin tam giac 3 la: ");
        tg3.HienThi();
    }
}

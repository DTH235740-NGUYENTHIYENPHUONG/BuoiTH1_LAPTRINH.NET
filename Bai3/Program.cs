using System.Text;

namespace Bai3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int n;
            tinhgiaithua gtn = new tinhgiaithua();
            Console.Write("Nhập số n = ");
            n = gtn.NhapMotSo();
            Console.WriteLine("Giai thừa của {0} là {1}", n, gtn.TinhGiaiThuaN(n));
            Console.ReadLine();
        }
    }
}
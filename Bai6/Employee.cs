using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Bai6
{
    internal class Employee
    {
        private string id;
        private string hoten;
        private int namsinh;
        private double bacluong;
        private static double lcb;


        //Các phương thức Properties để get/set giá trị cho các thuộc tính
        public string GetID()
        {
            return id;
        }
        public string GetName()
        {
            return hoten;
        }
        public int YearOfBirth()
        {
            return namsinh;
        }
        public double GetIncome()
        {
            return bacluong * lcb;
        }
        public void nhap()
        {
            Console.Write(" \t -Nhap dinh danh (id) nhan vien:");
            id = Console.ReadLine();
            Console.Write(" \t -Nhap ho ten nhan vien:");
            hoten = Console.ReadLine();
            Console.Write(" \t -Nhap nam sinh nhan vien:");
            namsinh = int.Parse(Console.ReadLine());
            Console.Write(" \t -Nhap bac luong nhan vien:");
            bacluong = double.Parse(Console.ReadLine());
            Console.Write(" \t -Nhap luong co ban nhan vien:");
            lcb= double.Parse(Console.ReadLine());
        }
        public void xuat()
        {
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Ten: " + hoten);
            Console.WriteLine("Nam sinh: " + namsinh);
            Console.WriteLine("Luong co ban: " + lcb);
            Console.WriteLine("Thu nhap: " + GetIncome());
        }
        public void  SetSalaryLevel(double bacluong)
        {
            bacluong = bacluong;
        }
        public static void SetBasicSalary(double lcb)
        {
            lcb = lcb;
        }
    }
}
    

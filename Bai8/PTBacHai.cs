using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai8
{
    internal class PTBacHai
    {
        private int soa;
        private int sob;
        private int soc;

        public int Soa
        {
            get { return soa; }
            set { soa = value; }
        }

        public int Sob
        {
            get { return sob; }
            set { sob = value; }
        }

        public int Soc
        {
            get { return soc; }
            set { soc = value; }
        }

        // ===== Constructor =====
        public PTBacHai()   // PTKT mặc định
        {
            soa = 1;
            sob = 0;
            soc = 0;
        }

        public PTBacHai(int x, int y, int z) // PTKT có tham số
        {
            soa = x;
            sob = y;
            soc = z;
        }

        //  Phương thức tính nghiệm 
        public string TinhNghiem()
        {
            if (soa == 0) // bậc nhất hoặc vô nghiệm
            {
                if (sob == 0)
                {
                    if (soc == 0)
                        return "Phuong trinh co vo so nghiem.";
                    else
                        return "Phuong trinh vo nghiem.";
                }
                else
                {
                    double x = -(double)soc / sob;
                    return $"Phuong trinh bac nhat, co mot nghiem duy nhat: x = {x}";
                }
            }

            // bậc hai
            double delta = sob * sob - 4 * soa * soc;

            if (delta < 0)
                return "Phuong trinh vo nghiem.";
            else if (delta == 0)
            {
                double x = -(double)sob / (2 * soa);
                return $"Phuong trinh co nghiem kep: x1 = x2 = {x}";
            }
            else
            {
                double x1 = (-sob + Math.Sqrt(delta)) / (2 * soa);
                double x2 = (-sob - Math.Sqrt(delta)) / (2 * soa);
                return $"Phuongg trinh co hai nghiem phan biet la: x1 = {x1}, x2 = {x2}";
            }
        }

        public void HienThi()
        {
            Console.WriteLine($"Phương trình: {soa}x^2 + {sob}x + {soc} = 0");
            Console.WriteLine(TinhNghiem());
            Console.WriteLine("|----------------------------------|");
        }
    }
}

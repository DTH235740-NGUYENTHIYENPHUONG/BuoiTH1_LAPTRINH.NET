using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7
{
    internal class TamGiac
    {
        private int canh1;
        private int canh2;
        private int canh3;

        public int Canh1
        {
            get { return canh1; }
            set { canh1 = value; }
        }

        public int Canh2
        {
            get { return canh2; }
            set { canh2 = value; }
        }

        public int Canh3
        {
            get { return canh3; }
            set { canh3 = value; }
        }

        public int ChuVi
        {
            get { return TinhChuVi(); }
        }

        public float DienTich
        {
            get { return TinhDienTich(); }
        }

        public string LoaiTamGiac
        {
            get { return XacDinhLoaiTamGiac(); }
        }

        
        // Constructor không tham số
        public TamGiac()
        {
            canh1 = 2;
            canh2 = 3;
            canh3 = -5; 
        }

        // Constructor có tham số
        public TamGiac(int a, int b, int c)
        {
            canh1 = a;
            canh2 = b;
            canh3 = c;
        }

        // ====== Phương thức ======
        public int TinhChuVi()
        {
            if (KTHopLe())
                return canh1 + canh2 + canh3;
            else
                return 0;
        }

        public float TinhDienTich()
        {
            if (KTHopLe())
            {
                float p = TinhChuVi() / 2.0f;
                return (float)Math.Sqrt(p * (p - canh1) * (p - canh2) * (p - canh3));
            }
            else
            {
                return 0;
            }
        }
        // Kiểm tra tam giác thỏa yêu cầu không
        private bool KTHopLe()
        {
            return (canh1 > 0 && canh2 > 0 && canh3 > 0
                    && canh1 + canh2 > canh3
                    && canh1 + canh3 > canh2
                    && canh2 + canh3 > canh1);
        }

        private string XacDinhLoaiTamGiac()
        {
            if (!KTHopLe())
                return "Day khong phai la tam giac";

            if (canh1 == canh2 && canh2 == canh3)
                return "Day la tam giac deu";
            else if (canh1 == canh2 || canh1 == canh3 || canh2 == canh3)
            {
                // kiểm tra tính vuông cân
                if (TGVuong())
                    return "Tam giác vuông cân";
                return "Tam giác cân";
            }
            else if (TGVuong())
                return "Tam giác vuông";
            else
                return "Tam giác thường";
        }

        private bool TGVuong()
        {
            int a2 = canh1 * canh1;
            int b2 = canh2 * canh2;
            int c2 = canh3 * canh3;
            return (a2 + b2 == c2 || a2 + c2 == b2 || b2 + c2 == a2);
        }

        public void HienThi()
        {
            Console.WriteLine($"Canh 1: {canh1}, Canh 2: {canh2}, Canh 3: {canh3}");
            Console.WriteLine($"Chu vi: {ChuVi}");
            Console.WriteLine($"Dien tich: {DienTich}");
            Console.WriteLine($"Loai tam giac: {LoaiTamGiac}");
            Console.WriteLine("-------------------------------");
        }
    }
}

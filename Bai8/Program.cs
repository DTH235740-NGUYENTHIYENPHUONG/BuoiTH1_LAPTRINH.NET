using Bai8;
public class Program
{
    public static void Main(string[] args)
    {
        // PTB2 mặc định
        PTBacHai pt1 = new PTBacHai();
        pt1.HienThi();

        // PTB2 có tham số
        PTBacHai pt2 = new PTBacHai(2, -3, 2);
        pt2.HienThi();

        PTBacHai pt3 = new PTBacHai(1, 5, 1);
        pt3.HienThi();

        PTBacHai pt4 = new PTBacHai(0, 2, -4);
        pt4.HienThi();
    }
}

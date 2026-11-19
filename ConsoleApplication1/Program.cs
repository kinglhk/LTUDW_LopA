using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Everyone!");
            Console.OutputEncoding = Encoding.UTF8;
            Congnhan cn = new Congnhan(7, "Nhật Duy", 35, false, "Tiểu Cần-Trà Vinh");
            cn.hienthi();
            Congnhan cn2 = new Congnhan(7, "Hoàng Khoa", 36, false, "Tiểu Cần-Trà Vinh");
            bool kq = cn.Equals(cn2);
            cn2.hienthi();
            Console.WriteLine(kq);
            Console.WriteLine(cn.ToString());
            Console.ReadLine();
        }
    }
}

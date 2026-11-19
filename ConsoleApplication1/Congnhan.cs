using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1
{
    class Congnhan: Nhansu
    {
        private int bac;
        
        public Congnhan(int bac, string ht, int tuoi, bool gt, string dc)
            :base (ht,tuoi,gt,dc)
        {
            this.bac = bac;
        }
        public override void hienthi()
        {
            base.hienthi();
            Console.WriteLine("thuộc tính riêng " + this.bac);
        }
    }
}

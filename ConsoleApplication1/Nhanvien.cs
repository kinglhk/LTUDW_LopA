using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1
{
    class Nhanvien : Nhansu
    {
        private string congviec;
        private string congviec1;
        public Nhanvien() :base()
        {
            this.congviec = "";
        }
        public Nhanvien(string congviec, string ht, int tuoi, bool gt, string dc)
            :base (ht, tuoi, gt, dc)
        {
            this.congviec = congviec;
        }

        public string Congviec
        {
            get
            {
                return congviec1;
            }

            set
            {
                congviec1 = value;
            }
        }

        public string congviec
        {

        }
    }
}

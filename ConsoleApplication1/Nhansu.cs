using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1
{
    internal class Nhansu
    {
        private string hoten;
        private int tuoi;
        private bool gioitinh;
        private string diachi;

        public string Hoten
        {
            get
            {
                return hoten;
            }

            set
            {
                hoten = value;
            }
        }

        public int Tuoi
        {
            get
            {
                return tuoi;
            }

            set
            {
                tuoi = value;
            }
        }

        public bool Gioitinh
        {
            get
            {
                return gioitinh;
            }

            set
            {
                gioitinh = value;
            }
        }

        public string Diachi
        {
            get
            {
                return diachi;
            }

            set
            {
                diachi = value;
            }
        }

        public Nhansu(string hoten, int tuoi, bool gioitinh, string diachi)
        {
            this.hoten = hoten;
            this.tuoi = tuoi;
            this.gioitinh = gioitinh;
            this.diachi = diachi;
        }

        public Nhansu()
        {
            this.hoten = "";
            this.tuoi = 0;
            this.gioitinh = true;
            this.diachi = "";
        }
        
        public override bool Equals(object obj)
        {
            if (obj is Nhansu)
            {
                Nhansu su = (Nhansu)obj;
                return
                hoten == su.hoten &&
                tuoi == su.tuoi &&
                gioitinh == su.gioitinh &&
                diachi == su.diachi;
            }
            return false;
        }
        public virtual void hienthi()
        {
        Console.WriteLine($"Họ và Tên: "+ this.hoten);
        Console.WriteLine($"Tuổi: "+ this.tuoi);
        Console.WriteLine($"Giới Tính: " + this.gioitinh);
        Console.WriteLine($"Địa chỉ: " + this.diachi);
        }
    }
}

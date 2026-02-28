using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLSinhVien
{
    internal class MonHoc
    {
        private string maMH;
        private string tenMH;
        private int soTC;

        public string MaMH { get => maMH; set => maMH = value; }
        public string TenMH { get => tenMH; set => tenMH = value; }
        public int SoTC { get => soTC; set => soTC = value; }
        public MonHoc() {
            this.maMH = null; 
            this.tenMH = null;
            this.soTC = 0;
        }

        public MonHoc(string maMH, string tenMH, int soTC)
        {
            this.maMH = maMH;
            this.tenMH = tenMH;
            this.soTC = soTC;
        }
    }
}

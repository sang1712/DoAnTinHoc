using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLSinhVien
{
    internal class SinhVien
    {
        private string maSV;
        private string hoTenSV;
        private DateTime ngaySinh;
        private string lop;
       
        public SinhVien() {
            this.MaSV = null;
            this.HoTenSV = null;
            this.NgaySinh=DateTime.Now;
            this.Lop = null;
        }

        public SinhVien(string maSV, string hoTen, DateTime ngaySinh, string lop)
        {
            this.maSV = maSV;
            this.hoTenSV = hoTen;
            this.ngaySinh = ngaySinh;
            this.lop = lop;
        }

        public string MaSV { get => maSV; set => maSV = value; }
        public string HoTenSV { get => hoTenSV; set => hoTenSV = value; }
        public DateTime NgaySinh { get => ngaySinh; set => ngaySinh = value; }
        public string Lop { get => lop; set => lop = value; }
    }
}

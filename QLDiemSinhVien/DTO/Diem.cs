using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    internal class Diem
    {
        private string maSV;
        private string maMH;
        private float diemQT;
        private float diemGK;
        private float diemCK;

        public string MaSV { get => maSV; set => maSV = value; }
        public string MaMH { get => maMH; set => maMH = value; }
        public float DiemQT { get => diemQT; set => diemQT = value; }
        public float DiemGK { get => diemGK; set => diemGK = value; }
        public float DiemCK { get => diemCK; set => diemCK = value; }

        public Diem()
        {
            this.maMH = null;
            this.maSV = null;
            this.diemQT = 0;
            this.diemGK = 0;
            this.diemCK = 0;
        }
        public Diem(string maSV, string maMH, float diemQT, float diemGK, float diemCK)
        {
            this.maSV = maSV;
            this.maMH = maMH;
            this.diemQT = diemQT;
            this.diemGK = diemGK;
            this.diemCK = diemCK;
        }
        public double DiemTrungBinh
        {
            get { return TinhDiemTrungBinh(); }
        }
        public double TinhDiemTrungBinh()
        {
            double diem = 0.0;
            diem = diemQT * 0.1 + diemGK * 0.3 + diemCK * 0.6;
            return diem;
        }
        public string Loai
        {
            get { return XepLoai(); }
        }
        public string XepLoai()
        {
            string loai = "";
            double diemTrungBinh = TinhDiemTrungBinh();
            if (diemTrungBinh < 5)
                loai = "yếu";
            else if (diemTrungBinh >= 5 && diemTrungBinh < 7)
                loai = "Trung bình";
            else if (diemTrungBinh >= 7 && diemTrungBinh < 8)
                loai = "Khá";
            else loai = "Giỏi";
            return loai;
        }
    }
}

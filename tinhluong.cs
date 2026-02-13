using System;
class NhanVien 
{
    public string HoTen;
    public NhanVien(string hoTen)
    {
        HoTen = hoTen;
    }
    public virtual double TinhLuong()
    {
        return 0;
    }
    public void XuatThongTin()
    {
        Console.WriteLine("Ho Ten: " + HoTen);
        Console.WriteLine("Luong: " + TinhLuong());
    }
}
class NhanVienFullTime : NhanVien
{
    public double LuongCung;
    public NhanVienFullTime(string hoTen, double luongCung) : base(hoTen)
    {
        LuongCung = luongCung;
    }
    public override double TinhLuong()
    {
        return LuongCung;
    } 
}
    class NhanVienPartTime : NhanVien
    {
        public int SoGioLam;
        public double LuongTheoGio;
        public NhanVienPartTime(string hoTen, int soGioLam, double luongTheoGio) : base(hoTen)
        {
            SoGioLam = soGioLam;
            LuongTheoGio = luongTheoGio;
        }
        public override double TinhLuong()
        {
            return SoGioLam * LuongTheoGio;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            NhanVienFullTime nv1 = new NhanVienFullTime("Bui Duc Minh", 10000000);
            NhanVienPartTime nv2 = new NhanVienPartTime("Tran Trung Hieu", 20, 50000);
            nv1.XuatThongTin();
            nv2.XuatThongTin();
        }
    }





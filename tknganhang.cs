using System;
using System.Collections.Generic;
class TaiKhoan
{
    public string TenChuTaiKhoan;
    public double SoDu;
    public TaiKhoan(string ten, double soDu)
    {
        TenChuTaiKhoan = ten;
        SoDu = soDu;
    }
    public virtual void RutTien(double soTien)
    {
        if (soTien <= SoDu)
        {
            SoDu -= soTien;
            Console.WriteLine(TenChuTaiKhoan + " rut thanh cong.so du con: " + SoDu);
        }
        else
        {
            Console.WriteLine(TenChuTaiKhoan + " khong du tien.");
        }
    }
}
class TaiKhoanVip : TaiKhoan
{
    public TaiKhoanVip(string ten, double soDu) : base(ten, soDu)
    {
    }
    public override void RutTien(double soTien)
    {
        if (SoDu - soTien >= -5000000)
        {
            SoDu -= soTien;
            Console.WriteLine(TenChuTaiKhoan + " (VIP) rut thanh cong.so du con: " + SoDu);
        }
        else
        {
            Console.WriteLine(TenChuTaiKhoan + " vuot qua han muc 5 trieu!");
        }
    }
}
class TaiKhoanTietKiem : TaiKhoan
{
    public TaiKhoanTietKiem(string ten, double soDu) : base(ten, soDu)
    {
    }
    public override void RutTien(double soTien)
    {
        double tongTien = soTien + 5000;

        if (tongTien <= SoDu)
        {
            SoDu -= tongTien;
            Console.WriteLine(TenChuTaiKhoan + " rut thanh cong (co phi 5000). So du con: " + SoDu);
        }
        else
        {
            Console.WriteLine(TenChuTaiKhoan + " khong đu tien (tinh ca phi).");
        }
    }
}
class Program
{
    static void Main(string[] args)
    {
        List<TaiKhoan> danhSach = new List<TaiKhoan>();
        danhSach.Add(new TaiKhoan("Minh", 200000));
        danhSach.Add(new TaiKhoanVip("Hieu", 200000));
        danhSach.Add(new TaiKhoanTietKiem("Hung", 200000));
        foreach (TaiKhoan tk in danhSach)
        {
            tk.RutTien(100000);
        }
    }
}

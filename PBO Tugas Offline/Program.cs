using System;
using System.Collections.Generic;

// ==========================================
// KELAS DASAR: Karyawan
// ==========================================
class Karyawan
{
    public string Nama { get; set; }
    public double Gaji { get; set; }

    public Karyawan(string nama, double gaji)
    {
        Nama = nama;
        Gaji = gaji;
    }

    public virtual void Kerja()
    {
        Console.WriteLine($"{Nama} sedang bekerja.");
    }

    public virtual void InfoKaryawan()
    {
        Console.WriteLine($"Nama : {Nama}");
        Console.WriteLine($"Gaji : Rp {Gaji:N0}");
    }
}

class Tetap : Karyawan
{
    public double Tunjangan { get; set; }

    public Tetap(string nama, double gaji, double tunjangan)
        : base(nama, gaji)
    {
        Tunjangan = tunjangan;
    }

    public double HitungGajiTotal()
    {
        return Gaji + Tunjangan;
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai karyawan tetap.");
    }

    public override void InfoKaryawan()
    {
        base.InfoKaryawan();
        Console.WriteLine($"Tunjangan : Rp {Tunjangan:N0}");
        Console.WriteLine($"Gaji Total: Rp {HitungGajiTotal():N0}");
    }
}

class Kontrak : Karyawan
{
    public int Durasi { get; set; }

    public Kontrak(string nama, double gaji, int durasi)
        : base(nama, gaji)
    {
        Durasi = durasi;
    }

    public void CekKontrak()
    {
        Console.WriteLine($"{Nama} memiliki kontrak selama {Durasi} bulan.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai karyawan kontrak.");
    }

    public override void InfoKaryawan()
    {
        base.InfoKaryawan();
        Console.WriteLine($"Durasi Kontrak: {Durasi} bulan");
    }
}

class Manager : Tetap
{
    public Manager(string nama, double gaji, double tunjangan)
        : base(nama, gaji, tunjangan) { }

    public void Memimpin()
    {
        Console.WriteLine($"Manager {Nama} sedang memimpin rapat tim.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Manager, mengelola tim dan proyek.");
    }

    public override void InfoKaryawan()
    {
        Console.WriteLine("--- Info Manager ---");
        base.InfoKaryawan();
    }
}

class Staff : Tetap
{
    public Staff(string nama, double gaji, double tunjangan)
        : base(nama, gaji, tunjangan) { }

    public void KerjakanTugas()
    {
        Console.WriteLine($"Staff {Nama} sedang mengerjakan tugas harian.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Staff, menjalankan tugas operasional.");
    }

    public override void InfoKaryawan()
    {
        Console.WriteLine("--- Info Staff ---");
        base.InfoKaryawan();
    }
}

class Magang : Kontrak
{
    public Magang(string nama, double gaji, int durasi)
        : base(nama, gaji, durasi) { }

    public void Belajar()
    {
        Console.WriteLine($"Magang {Nama} sedang belajar dan mengamati pekerjaan.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Magang, belajar sambil membantu tim.");
    }

    public override void InfoKaryawan()
    {
        Console.WriteLine("--- Info Magang ---");
        base.InfoKaryawan();
    }
}

class Freelancer : Kontrak
{
    public Freelancer(string nama, double gaji, int durasi)
        : base(nama, gaji, durasi) { }

    public void AmbilProyek()
    {
        Console.WriteLine($"Freelancer {Nama} sedang mengambil proyek baru.");
    }

    public override void Kerja()
    {
        Console.WriteLine($"{Nama} bekerja sebagai Freelancer, mengerjakan proyek secara mandiri.");
    }

    public override void InfoKaryawan()
    {
        Console.WriteLine("--- Info Freelancer ---");
        base.InfoKaryawan();
    }
}

class Perusahaan
{
    private List<Karyawan> daftarKaryawan = new List<Karyawan>();

    public void TambahKaryawan(Karyawan karyawan)
    {
        daftarKaryawan.Add(karyawan);
        Console.WriteLine($"Karyawan '{karyawan.Nama}' berhasil ditambahkan.");
    }

    public void DaftarKaryawan()
    {
        Console.WriteLine("\n========== DAFTAR KARYAWAN PERUSAHAAN ==========");
        foreach (var k in daftarKaryawan)
        {
            k.InfoKaryawan();
            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("============================================");
        Console.WriteLine("     SISTEM MANAJEMEN KARYAWAN - PBO C     ");
        Console.WriteLine("============================================\n");

        Perusahaan perusahaan = new Perusahaan();

        Manager manager1 = new Manager("Budi Santoso", 15000000, 5000000);
        Staff staff1 = new Staff("Ani Wijaya", 8000000, 1500000);
        Magang magang1 = new Magang("Cici Rahma", 2000000, 6);
        Freelancer freelancer1 = new Freelancer("Dedi Kurniawan", 5000000, 3);

        Console.WriteLine("--- Menambahkan Karyawan ---");
        perusahaan.TambahKaryawan(manager1);
        perusahaan.TambahKaryawan(staff1);
        perusahaan.TambahKaryawan(magang1);
        perusahaan.TambahKaryawan(freelancer1);

        perusahaan.DaftarKaryawan();

        Console.WriteLine("===== SOAL 1: method Kerja() =====");
        manager1.Kerja();
        freelancer1.Kerja();
        Console.WriteLine();

        Console.WriteLine("===== SOAL 2: method Memimpin() =====");
        manager1.Memimpin();
        Console.WriteLine();

        Console.WriteLine("===== SOAL 3: Informasi Lengkap Manager =====");
        Console.WriteLine($"Nama     : {manager1.Nama}");
        Console.WriteLine($"Gaji     : Rp {manager1.Gaji:N0}");
        Console.WriteLine($"Tunjangan: Rp {manager1.Tunjangan:N0}");
        Console.WriteLine($"Total    : Rp {manager1.HitungGajiTotal():N0}");
        Console.WriteLine();

        Console.WriteLine("===== SOAL 4: method Belajar() =====");
        magang1.Belajar();
        Console.WriteLine();

        
        Console.WriteLine("===== SOAL 5: Polymorphism =====");
        Karyawan karyawanPolymorphism = new Staff("Eko Prasetyo", 9000000, 2000000);
        karyawanPolymorphism.Kerja();
        Console.WriteLine();

        Console.WriteLine("===== DEMO POLYMORPHISM (semua karyawan) =====");
        List<Karyawan> semuaKaryawan = new List<Karyawan>
        {
            manager1, staff1, magang1, freelancer1
        };
        foreach (var k in semuaKaryawan)
        {
            k.Kerja();
        }
        Console.WriteLine();

        Console.WriteLine("===== METHOD KHUSUS PER KELAS =====");
        manager1.Memimpin();
        staff1.KerjakanTugas();
        magang1.Belajar();
        freelancer1.AmbilProyek();
        magang1.CekKontrak();
        freelancer1.CekKontrak();
        Console.WriteLine($"Gaji Total Manager: Rp {manager1.HitungGajiTotal():N0}");
        Console.WriteLine($"Gaji Total Staff  : Rp {staff1.HitungGajiTotal():N0}");
    }
}
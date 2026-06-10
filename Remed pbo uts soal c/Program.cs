using System;
using System.Collections.Generic;

class RiwayatNonton
{
    private string jenisStudio;
    private int jumlahTiket;
    private string tanggalNonton;

    public RiwayatNonton(string jenisStudio, int jumlahTiket, string tanggalNonton)
    {
        this.jenisStudio = jenisStudio;
        this.jumlahTiket = jumlahTiket;
        this.tanggalNonton = tanggalNonton;
    }

    public string JenisStudio => jenisStudio;
    public int JumlahTiket => jumlahTiket;
    public string TanggalNonton => tanggalNonton;
}


abstract class TiketBioskop
{
    
    private string namaPenonton;
    private string idBooking;
    private string judulFilm;

    
    private List<RiwayatNonton> daftarRiwayat = new List<RiwayatNonton>();

   
    public TiketBioskop(string namaPenonton, string idBooking, string judulFilm)
    {
        this.namaPenonton = namaPenonton;
        this.idBooking = idBooking;
        this.judulFilm = judulFilm;
    }

    
    public string NamaPenonton
    {
        get => namaPenonton;
        set => namaPenonton = value;
    }

    public string IdBooking
    {
        get => idBooking;
        set => idBooking = value;
    }

    public string JudulFilm
    {
        get => judulFilm;
        set => judulFilm = value;
    }

   
    public void TampilInfo()
    {
        Console.WriteLine($"Nama: {namaPenonton} | ID: {idBooking} | Film: {judulFilm}");
    }

    
    public abstract double HitungTotalHarga();

    public void TambahRiwayat(RiwayatNonton riwayat)
    {
        daftarRiwayat.Add(riwayat);
    }

    public void CetakRiwayat()
    {
        for (int i = 0; i < daftarRiwayat.Count; i++)
        {
            RiwayatNonton r = daftarRiwayat[i];
            Console.WriteLine($"{i + 1}. {r.JenisStudio} | {r.JumlahTiket} tiket | {r.TanggalNonton}");
        }
    }
}

class TiketReguler : TiketBioskop
{
    private double hargaTiket;
    private int jumlahTiket;

    public TiketReguler(string namaPenonton, string idBooking, string judulFilm,
                        double hargaTiket, int jumlahTiket)
        : base(namaPenonton, idBooking, judulFilm)
    {
        this.hargaTiket = hargaTiket;
        this.jumlahTiket = jumlahTiket;
    }

    public double HargaTiket
    {
        get => hargaTiket;
        set => hargaTiket = value;
    }

    public int JumlahTiket
    {
        get => jumlahTiket;
        set => jumlahTiket = value;
    }

  
    public override double HitungTotalHarga()
    {
        return jumlahTiket * hargaTiket;
    }
}


class TiketPremiere : TiketBioskop
{
    private double hargaTiket;
    private double biayaLounge;
    private int jumlahTiket;

    public TiketPremiere(string namaPenonton, string idBooking, string judulFilm,
                         double hargaTiket, double biayaLounge, int jumlahTiket)
        : base(namaPenonton, idBooking, judulFilm)
    {
        this.hargaTiket = hargaTiket;
        this.biayaLounge = biayaLounge;
        this.jumlahTiket = jumlahTiket;
    }

    public double HargaTiket
    {
        get => hargaTiket;
        set => hargaTiket = value;
    }

    public double BiayaLounge
    {
        get => biayaLounge;
        set => biayaLounge = value;
    }

    public int JumlahTiket
    {
        get => jumlahTiket;
        set => jumlahTiket = value;
    }

   
    public override double HitungTotalHarga()
    {
        return (jumlahTiket * hargaTiket) + biayaLounge;
    }
}

class OOPCinema
{
    static void Main(string[] args)
    {
       
        TiketPremiere tiket = new TiketPremiere(
            namaPenonton: "Andi",
            idBooking: "BKS02",
            judulFilm: "Spider-Man",
            hargaTiket: 75000,
            biayaLounge: 25000,
            jumlahTiket: 3
        );

       
        tiket.TampilInfo();

        
        Console.WriteLine($"Total: Rp {(int)tiket.HitungTotalHarga()}");

        tiket.TambahRiwayat(new RiwayatNonton("Premiere", 3, "12-10-2025"));

        
        tiket.CetakRiwayat();
    }
}

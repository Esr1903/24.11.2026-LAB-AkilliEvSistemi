// 1306220178_Esra_Karadağ 

using System;
using System.Collections.Generic;

// Cihaz türlerini enum ile tanımladım
public enum CihazTuru
{
    Lamba,
    Klima,
    GuvenlikSistemi
}

// Lamba ve klimanın ortak ayarlanabilir davranışını tanımladım
public interface IAyarlanabilir
{
    void Ayarla(int yeniDeger);
}

// Bütün cihazların ortak özelliklerini abstract sınıfta topladım
public abstract class Cihaz
{
    public string Kimlik { get; private set; }
    public string Ad { get; private set; }
    public CihazTuru Tur { get; private set; }
    public bool AcikMi { get; private set; }

    protected Cihaz(string kimlik, string ad, CihazTuru tur)
    {
        Kimlik = kimlik;
        Ad = ad;
        Tur = tur;
        AcikMi = false;
    }

    public void Ac()
    {
        if (AcikMi)
        {
            throw new InvalidOperationException("Cihaz zaten açık");
        }

        AcikMi = true;
        Console.WriteLine("Cihaz açıldı");
    }

    public void Kapat()
    {
        if (!AcikMi)
        {
            throw new InvalidOperationException("Cihaz zaten kapalı");
        }

        AcikMi = false;
        Console.WriteLine("Cihaz kapatıldı");
    }

    // Ortak cihaz bilgilerini göstermek için virtual kullandım
    public virtual void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.WriteLine($"Tür: {Tur}");
        Console.WriteLine($"Durum: {(AcikMi ? "Açık" : "Kapalı")}");
    }
}

// Lamba sınıfını Cihaz sınıfından türettim
public class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }

    public Lamba(string kimlik, string ad) : base(kimlik, ad, CihazTuru.Lamba)
    {
        Parlaklik = 50;
    }

    // Parlaklık değerini 1-100 arasında kontrol ettim
    public void Ayarla(int yeniDeger)
    {
        if (yeniDeger < 1 || yeniDeger > 100)
        {
            throw new ArgumentException("Parlaklık 1-100 arasında olmalıdır, mevcut değer korunmuştur");
        }

        Parlaklik = yeniDeger;
        Console.WriteLine($"Yeni parlaklık: %{Parlaklik}");
    }

    // Lamba bilgilerine parlaklık özelliğini ekledim
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Parlaklık: %{Parlaklik}");
    }
}

// Klima sınıfını Cihaz sınıfından türettim
public class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik { get; private set; }

    public Klima(string kimlik, string ad) : base(kimlik, ad, CihazTuru.Klima)
    {
        HedefSicaklik = 24;
    }

    // Sıcaklık değerini 16-30 arasında kontrol ettim
    public void Ayarla(int yeniDeger)
    {
        if (yeniDeger < 16 || yeniDeger > 30)
        {
            throw new ArgumentException("Sıcaklık 16-30 arasında olmalıdır, mevcut değer korunmuştur");
        }

        HedefSicaklik = yeniDeger;
        Console.WriteLine($"Yeni hedef sıcaklık: {HedefSicaklik} °C");
    }

    // Klima bilgilerine hedef sıcaklık özelliğini ekledim
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Hedef sıcaklık: {HedefSicaklik} °C");
    }
}

// Güvenlik sistemi sınıfını Cihaz sınıfından türettim
public class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad) : base(kimlik, ad, CihazTuru.GuvenlikSistemi)
    {
    }
}

class Program
{
    // Cihazları ortak bir listede sakladım
    static List<Cihaz> cihazlar = new List<Cihaz>();

    static void Main(string[] args)
    {
        // Başlangıçta üç farklı cihaz oluşturdum
        cihazlar.Add(new Lamba("1", "Salon Lambası"));
        cihazlar.Add(new Klima("2", "Salon Kliması"));
        cihazlar.Add(new GuvenlikSistemi("3", "Ev Güvenliği"));

        bool devam = true;

        while (devam)
        {
            Console.WriteLine("\n1 - Cihazları Listele");
            Console.WriteLine("2 - Yeni Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Aç");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("0 - Çıkış");
            Console.Write("Seçiminiz: ");

            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    CihazlariListele();
                    break;

                case "2":
                    CihazEkle();
                    break;

                case "3":
                    CihazDurumDegistir(true);
                    break;

                case "4":
                    CihazDurumDegistir(false);
                    break;

                case "5":
                    CihazAyarla();
                    break;

                case "0":
                    devam = false;
                    break;

                default:
                    Console.WriteLine("Geçersiz menü seçimi");
                    break;
            }
        }
    }

    // Listedeki bütün cihazları bilgileriyle gösterdim
    static void CihazlariListele()
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Listede cihaz bulunmamakta");
            return;
        }

        foreach (Cihaz cihaz in cihazlar)
        {
            Console.WriteLine();
            cihaz.BilgileriGoster();
        }
    }

    // Yeni cihaz eklerken aynı kimliğin kullanılmasını engelledim
    static void CihazEkle()
    {
        Console.WriteLine("1 - Lamba");
        Console.WriteLine("2 - Klima");
        Console.WriteLine("3 - Güvenlik Sistemi");
        Console.Write("Cihaz türünü seçiniz: ");

        string turSecimi = Console.ReadLine();

        if (turSecimi != "1" && turSecimi != "2" && turSecimi != "3")
        {
            Console.WriteLine("Geçersiz cihaz türü");
            return;
        }

        Console.Write("Cihaz kimliği: ");
        string kimlik = Console.ReadLine();

        if (CihazBul(kimlik) != null)
        {
            Console.WriteLine("Bu kimliğe sahip cihaz zaten mevcut");
            return;
        }

        Console.Write("Cihaz adı: ");
        string ad = Console.ReadLine();

        Cihaz yeniCihaz = null;

        switch (turSecimi)
        {
            case "1":
                yeniCihaz = new Lamba(kimlik, ad);
                break;

            case "2":
                yeniCihaz = new Klima(kimlik, ad);
                break;

            case "3":
                yeniCihaz = new GuvenlikSistemi(kimlik, ad);
                break;
        }

        cihazlar.Add(yeniCihaz);
        Console.WriteLine("Yeni cihaz başarıyla eklendi");
    }

    // Girilen kimliğe göre cihazı buldum
    static Cihaz CihazBul(string kimlik)
    {
        return cihazlar.Find(c => c.Kimlik == kimlik);
    }

    // Seçilen cihazın açma ve kapatma işlemlerini gerçekleştirdim
    static void CihazDurumDegistir(bool ac)
    {
        Console.Write("Cihaz kimliğini giriniz: ");
        string kimlik = Console.ReadLine();

        Cihaz cihaz = CihazBul(kimlik);

        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadı");
            return;
        }

        try
        {
            if (ac)
            {
                cihaz.Ac();
            }
            else
            {
                cihaz.Kapat();
            }
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine($"Hata: {e.Message}");
        }
    }

    // Seçilen cihazın ayarlanabilir olup olmadığını kontrol ettim
    static void CihazAyarla()
    {
        Console.Write("Ayarlanacak cihazın kimliğini gir ");
        string kimlik = Console.ReadLine();

        Cihaz cihaz = CihazBul(kimlik);

        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadı");
            return;
        }

        if (!(cihaz is IAyarlanabilir))
        {
            Console.WriteLine("Güvenlik sistemi ayarlanabilir değil");
            return;
        }

        if (!cihaz.AcikMi)
        {
            Console.WriteLine("Kapalı cihaz ayarlanmaz");
            return;
        }

        if (cihaz is Lamba)
        {
            Console.Write("Yeni parlaklık değerini gir ");
        }
        else if (cihaz is Klima)
        {
            Console.Write("Yeni hedef sıcaklığı gir ");
        }

        if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
        {
            Console.WriteLine("Geçersiz değer girdin ayarı değiştirmedik");
            return;
        }

        try
        {
            IAyarlanabilir ayarlanabilir = (IAyarlanabilir)cihaz;
            ayarlanabilir.Ayarla(yeniDeger);
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"Hata: {e.Message}");
        }
    }
}

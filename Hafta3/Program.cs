//1306220178-Esra Karadağ
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

// Bildirim servislerinin ortak davranışını tanımladım
public interface IBildirimServisi
{
    void Gonder(string mesaj);
}
// Bildirimlerin konsola yazdırılmasını sağladım
public class KonsolBildirimServisi : IBildirimServisi
{
    public void Gonder(string mesaj)
    {
        Console.WriteLine($"Bildirim: {mesaj}");
    }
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
        if (string.IsNullOrWhiteSpace(kimlik))
        {
            throw new ArgumentException("Cihaz kimliği boş olamaz");
        }

        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new ArgumentException("Cihaz adı boş olamaz");
        }

        Kimlik = kimlik;
        Ad = ad;
        Tur = tur;
        AcikMi = false;
    }
    // Açma ve kapatma metotlarında yalnızca cihazın durumunu değiştirdim
    public void Ac()
    {
        if (AcikMi)
        {
            throw new InvalidOperationException("Cihaz zaten açık");
        }

        AcikMi = true;
    }
    public void Kapat()
    {
        if (!AcikMi)
        {
            throw new InvalidOperationException("Cihaz zaten kapalı");
        }

        AcikMi = false;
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

    // Geçersiz parlaklık girildiğinde mevcut değerin korunmasını sağladım
    public void Ayarla(int yeniDeger)
    {
        if (yeniDeger < 1 || yeniDeger > 100)
        {
            throw new ArgumentException("Parlaklık 1-100 arasında olmalıdır, mevcut değer korunmuştur");
        }

        Parlaklik = yeniDeger;
    }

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

    // Geçersiz sıcaklık girildiğinde mevcut değerin korunmasını sağladım
    public void Ayarla(int yeniDeger)
    {
        if (yeniDeger < 16 || yeniDeger > 30)
        {
            throw new ArgumentException("Sıcaklık 16-30 arasında olmalıdır, mevcut değer korunmuştur");
        }

        HedefSicaklik = yeniDeger;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Hedef sıcaklık: {HedefSicaklik} °C");
    }
}
// Güvenlik sistemini ayarlanabilir interface kullanmadan oluşturdum
public class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad) : base(kimlik, ad, CihazTuru.GuvenlikSistemi)
    {
    }
}
// Cihaz yönetim işlemlerini Program sınıfından ayırdım
public class CihazYoneticisi
{
    private readonly List<Cihaz> cihazlar = new List<Cihaz>();
    private readonly IBildirimServisi bildirimServisi;

    // Bildirim servisini constructor üzerinden dışarıdan aldım
    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        this.bildirimServisi = bildirimServisi;
    }

    // Aynı kimliğe sahip cihazların eklenmesini engelledim
    public void CihazEkle(Cihaz cihaz)
    {
        if (cihazlar.Exists(c => c.Kimlik == cihaz.Kimlik))
        {
            throw new ArgumentException("Bu kimliğe sahip cihaz zaten mevcut");
        }

        cihazlar.Add(cihaz);
        bildirimServisi.Gonder($"{cihaz.Ad} sisteme eklendi");
    }
    // Girilen kimliğe göre cihazı buldum
    public Cihaz CihazBul(string kimlik)
    {
        if (string.IsNullOrWhiteSpace(kimlik))
        {
            throw new ArgumentException("Geçersiz cihaz kimliği");
        }

        Cihaz cihaz = cihazlar.Find(c => c.Kimlik == kimlik);

        if (cihaz == null)
        {
            throw new ArgumentException("Cihaz bulunamadı");
        }

        return cihaz;
    }
    // Listedeki bütün cihazların bilgilerini gösterdim
    public void CihazlariListele()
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
    // Cihaz başarıyla açıldığında bildirim gönderdim
    public void CihazAc(string kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        cihaz.Ac();
        bildirimServisi.Gonder($"{cihaz.Ad} açıldı");
    }
    // Cihaz başarıyla kapatıldığında bildirim gönderdim
    public void CihazKapat(string kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        cihaz.Kapat();
        bildirimServisi.Gonder($"{cihaz.Ad} kapatıldı");
    }
    // Cihazın ayarlanabilir ve açık olup olmadığını kontrol ettim
    public Cihaz AyarlanabilirCihazBul(string kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);

        if (!(cihaz is IAyarlanabilir))
        {
            throw new InvalidOperationException("Bu cihaz ayarlanabilir değil");
        }

        if (!cihaz.AcikMi)
        {
            throw new InvalidOperationException("Kapalı cihaz ayarlanamaz");
        }

        return cihaz;
    }
    // Başarılı ayarlama işleminden sonra cihaz türüne uygun bildirim gönderdim
    public void CihazAyarla(string kimlik, int yeniDeger)
    {
        Cihaz cihaz = AyarlanabilirCihazBul(kimlik);

        IAyarlanabilir ayarlanabilir = (IAyarlanabilir)cihaz;
        ayarlanabilir.Ayarla(yeniDeger);

        if (cihaz is Lamba)
        {
            bildirimServisi.Gonder($"{cihaz.Ad} parlaklığı %{yeniDeger} olarak ayarlandı");
        }
        else if (cihaz is Klima)
        {
            bildirimServisi.Gonder($"{cihaz.Ad} {yeniDeger} dereceye ayarlandı");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Dependency Injection ile kullanılacak bildirim servisini dışarıdan verdim
        IBildirimServisi bildirim = new KonsolBildirimServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirim);

        // Başlangıç cihazlarını yönetici sınıfı üzerinden ekledim
        yonetici.CihazEkle(new Lamba("1", "Salon Lambası"));
        yonetici.CihazEkle(new Klima("2", "Salon Kliması"));
        yonetici.CihazEkle(new GuvenlikSistemi("3", "Ev Güvenliği"));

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

            // Hata oluştuğunda programın çalışmaya devam etmesini sağladım
            try
            {
                switch (secim)
                {
                    case "1":
                        yonetici.CihazlariListele();
                        break;

                    case "2":
                        YeniCihazEkle(yonetici);
                        break;

                    case "3":
                        Console.Write("Cihaz kimliğini gir: ");
                        yonetici.CihazAc(Console.ReadLine());
                        break;

                    case "4":
                        Console.Write("Cihaz kimliğini gir: ");
                        yonetici.CihazKapat(Console.ReadLine());
                        break;

                    case "5":
                        CihazAyarlama(yonetici);
                        break;

                    case "0":
                        devam = false;
                        break;

                    default:
                        Console.WriteLine("Geçersiz menü seçimi");
                        break;
                }
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Hata: {e.Message}");
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine($"Hata: {e.Message}");
            }
        }
    }
    // Kullanıcıdan yeni cihazın bilgilerini aldım
    static void YeniCihazEkle(CihazYoneticisi yonetici)
    {
        Console.WriteLine("1 - Lamba");
        Console.WriteLine("2 - Klima");
        Console.WriteLine("3 - Güvenlik Sistemi");
        Console.Write("Cihaz türünü seç: ");

        string turSecimi = Console.ReadLine();

        if (turSecimi != "1" && turSecimi != "2" && turSecimi != "3")
        {
            throw new ArgumentException("Geçersiz cihaz türü");
        }

        Console.Write("Cihaz kimliği: ");
        string kimlik = Console.ReadLine();

        Console.Write("Cihaz adı: ");
        string ad = Console.ReadLine();

        switch (turSecimi)
        {
            case "1":
                yonetici.CihazEkle(new Lamba(kimlik, ad));
                break;

            case "2":
                yonetici.CihazEkle(new Klima(kimlik, ad));
                break;

            case "3":
                yonetici.CihazEkle(new GuvenlikSistemi(kimlik, ad));
                break;
        }
    }
    // Kullanıcıdan ayarlanacak cihazın kimliğini ve yeni değerini aldım
    static void CihazAyarlama(CihazYoneticisi yonetici)
    {
        Console.Write("Ayarlanacak cihazın kimliğini gir: ");
        string kimlik = Console.ReadLine();

        Cihaz cihaz = yonetici.AyarlanabilirCihazBul(kimlik);

        if (cihaz is Lamba)
        {
            Console.Write("Yeni parlaklık değerini gir: ");
        }
        else if (cihaz is Klima)
        {
            Console.Write("Yeni hedef sıcaklığı gir: ");
        }

        if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
        {
            throw new ArgumentException("Geçersiz değer girdin, mevcut ayar korunmuştur");
        }

        yonetici.CihazAyarla(kimlik, yeniDeger);
    }
}

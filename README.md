# Akıllı Ev Yönetim Sistemi

## Hafta 3 - Bildirim Sistemi

### 1. CihazYoneticisi neden oluşturuldu?

İkinci haftada cihaz ekleme, bulma, listeleme, açma, kapatma ve ayarlama işlemlerinin tamamını Program sınıfında yapıyordum. Bu yüzden cihazlarla ilgili işlemleri CihazYoneticisi adında ayrı bir sınıfta topladım. Program sınıfında ise menü ve kullanıcıdan veri alma işlemlerini bıraktım. Böylece kodun daha düzenli, anlaşılır ve geliştirilebilir olmasını sağladım.

### 2. CihazYoneticisi neden doğrudan KonsolBildirimServisine bağlı değildir?

CihazYoneticisi doğrudan KonsolBildirimServisine bağlı olsaydı ileride farklı bir bildirim yöntemi eklemek istediğimde bu sınıfı da değiştirmem gerekirdi. Bunun yerine IBildirimServisi interface'ini kullandım. Böylece CihazYoneticisi bildirimin nasıl gönderildiğini bilmeden sadece Gonder metodunu çağırabiliyor.

### 3. Bildirim servisi neden constructor üzerinden verilmektedir?

Main metodunda KonsolBildirimServisi nesnesini oluşturdum ve constructor üzerinden CihazYoneticisi sınıfına verdim. Böylece Dependency Injection yöntemini kullanarak hangi bildirim servisinin kullanılacağını dışarıdan belirledim ve somut sınıflara olan bağımlılığı azalttım.

### 4. Kullanılan SOLID prensipleri ve kullanım amaçları

- SRP (Tek Sorumluluk Prensibi): Menü, cihaz yönetimi ve bildirim gönderme işlemlerini ayrı sınıflarda tuttum.
- OCP (Açık/Kapalı Prensibi): CihazYoneticisi sınıfını değiştirmeden yeni bildirim servislerinin eklenebilmesini sağladım.
- LSP (Liskov Yerine Geçme Prensibi): Lamba, Klima ve GuvenlikSistemi nesnelerini ortak Cihaz türü üzerinden kullanarak açma, kapatma ve listeleme işlemlerini gerçekleştirdim.
- ISP (Arayüz Ayırma Prensibi): IAyarlanabilir interface'ini yalnızca Lamba ve Klima sınıflarında kullandım. Güvenlik sistemini ihtiyaç duymadığı bir metodu gerçekleştirmek zorunda bırakmadım.
- DIP (Bağımlılığın Tersine Çevrilmesi Prensibi): CihazYoneticisi sınıfının doğrudan KonsolBildirimServisine değil, IBildirimServisi interface'ine bağımlı olmasını sağladım.

## Hafta 4 - Otomasyon Senaryoları ve Final Sürüm

### 1. Projenin Amacı

Bu projede C# kullanarak lamba, klima ve güvenlik sistemlerinin yönetilebildiği bir akıllı ev uygulaması geliştirdim. Dört hafta boyunca projeye yeni özellikler ekleyerek OOP kavramlarını ve SOLID prensiplerini uyguladım. Son haftada otomasyon senaryolarını ve dosya kayıt işlemlerini ekledim.

### 2. Temel Özellikler

- Cihaz ekleme, listeleme, açma ve kapatma
- Lamba parlaklığını 1-100 arasında ayarlama
- Klima sıcaklığını 16-30 derece arasında ayarlama
- Cihaz kapatılıp açıldığında ayar değerini koruma
- Başarılı işlemlerde bildirim gönderme
- Otomasyon senaryolarını çalıştırma
- İşlemleri dosyaya kaydetme ve işlem geçmişini görüntüleme
- Hatalı girişlerde programın çalışmaya devam etmesi

**Evden Çıkış Senaryosu:** Bütün lambaları ve klimaları kapatır, güvenlik sistemlerini açar.

**Gece Senaryosu:** Bütün lambaları kapatır, klimaları açarak 26 dereceye ayarlar ve güvenlik sistemlerini açar.

**İşlem Geçmişi:** Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemlerini tarih ve saat bilgileriyle islem_gecmisi.txt dosyasına kaydettim. File.AppendAllText metodunu kullanarak eski kayıtların silinmemesini sağladım.

### 3. Kullanılan OOP Kavramları

- Encapsulation (Kapsülleme): Cihaz özelliklerini private set kullanarak korudum.
- Inheritance (Kalıtım): Lamba, Klima ve GuvenlikSistemi sınıflarını Cihaz sınıfından türettim.
- Abstraction (Soyutlama): Abstract sınıf ve interface kullanarak ortak özellikleri ve davranışları tanımladım.
- Polymorphism (Çok Biçimlilik): Virtual ve override kullandım. Farklı senaryoları ISenaryo interface'i üzerinden çalıştırdım.

### 4. Kullanılan SOLID Prensipleri

- SRP: Cihaz yönetimi, bildirim, senaryo ve dosya işlemlerini ayrı sınıflarda tuttum.
- OCP: Mevcut senaryo çalıştırma metodunu değiştirmeden yeni senaryolar eklenebilmesini sağladım.
- LSP: Alt cihaz sınıflarını ortak Cihaz türü üzerinden kullandım.
- ISP: IAyarlanabilir interface'ini sadece lamba ve klima sınıflarında kullandım.
- DIP: Bildirim işlemlerinde IBildirimServisi interface'ini kullandım ve bildirim servisini constructor üzerinden verdim.

### 5. Programın Nasıl Çalıştırılacağı

Projeyi C# ve .NET Framework 4.7.2 kullanarak geliştirdim.

Visual Studio üzerinden AkilliEvSistemi.slnx dosyası açılarak Hafta4 projesi başlangıç projesi olarak seçilip çalıştırılabilir.

VS Code terminalinden derlemek için:

`dotnet build .\Hafta4\Hafta4.csproj`

Programı çalıştırmak için:

`.\Hafta4\bin\Debug\Hafta4.exe`

Program açıldıktan sonra menüdeki seçenekler kullanılarak cihaz işlemleri, senaryolar ve işlem geçmişi yönetilebilir. İşlem geçmişi dosyası Hafta4/bin/Debug klasöründe otomatik olarak oluşturulur.

### Final Kontrolü

Hocanın belirttiği 8 final testini ve 9 hatalı giriş kontrolünü gerçekleştirdim. Testlerin tamamı başarılı oldu. Ayrıca gece senaryosunun, yeni cihaz ekleme işleminin ve dosya kayıtlarının doğru çalıştığını kontrol ettim.
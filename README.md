

\# Akıllı Ev Yönetim Sistemi



\# Hafta 3 - Bildirim Sistemi



&#x20;1. CihazYoneticisi neden oluşturuldu?



İkinci haftada cihaz ekleme, bulma, listeleme, açma, kapatma ve ayarlama işlemlerinin tamamını Program sınıfında yapıyordum. Bu yüzden cihazlarla ilgili işlemleri CihazYoneticisi adında ayrı bir sınıfta topladım. Program sınıfında ise menü ve kullanıcıdan veri alma işlemlerini bıraktım. Böylece kodun daha düzenli, anlaşılır ve geliştirilebilir olmasını sağladım.



&#x20;2. CihazYoneticisi neden doğrudan KonsolBildirimServisine bağlı değildir?



CihazYoneticisi doğrudan KonsolBildirimServisine bağlı olsaydı ileride farklı bir bildirim yöntemi eklemek istediğimde bu sınıfı da değiştirmem gerekirdi. Bunun yerine IBildirimServisi interface'ini kullandım. Böylece CihazYoneticisi bildirimin nasıl gönderildiğini bilmeden sadece Gonder metodunu çağırabiliyor.



&#x20;3. Bildirim servisi neden constructor üzerinden verilmektedir?



Main metodunda KonsolBildirimServisi nesnesini oluşturdum ve constructor üzerinden CihazYoneticisi sınıfına verdim. Böylece Dependency Injection yöntemini kullanarak hangi bildirim servisinin kullanılacağını dışarıdan belirledim ve somut sınıflara olan bağımlılığı azalttım.



&#x20;4. Kullanılan SOLID prensipleri ve kullanım amaçları



\- SRP (Tek Sorumluluk Prensibi):\*\* Menü, cihaz yönetimi ve bildirim gönderme işlemlerini ayrı sınıflarda tuttum.



\- OCP (Açık/Kapalı Prensibi):\*\* CihazYoneticisi sınıfını değiştirmeden yeni bildirim servislerinin eklenebilmesini sağladım.



\- LSP (Liskov Yerine Geçme Prensibi):\*\* Lamba, Klima ve GuvenlikSistemi nesnelerini ortak Cihaz türü üzerinden kullanarak açma, kapatma ve listeleme işlemlerini gerçekleştirdim.



\- ISP (Arayüz Ayırma Prensibi):\*\* IAyarlanabilir interface'ini yalnızca Lamba ve Klima sınıflarında kullandım. Güvenlik sistemini ihtiyaç duymadığı bir metodu gerçekleştirmek zorunda bırakmadım.



\- DIP (Bağımlılığın Tersine Çevrilmesi Prensibi):\*\* CihazYoneticisi sınıfının doğrudan KonsolBildirimServisine değil, IBildirimServisi interface'ine bağımlı olmasını sağladım.




# Kutuphane-admin-ve-kullanici-programi

C# ve SQL kullanılarak geliştirilmiştir

Kütüphane Otomasyon Sistemi



Bu projede iki ana bölüm bulunmaktadır: Admin Paneli ve Kullanıcı Paneli.



--------------------------------------------------



Admin Paneli



Sisteme kullanıcı adı ile giriş yapıldıktan sonra admin paneli açılmaktadır. Admin paneli, kütüphane yönetimi için gerekli tüm temel işlemleri içermektedir.



Admin panelinde bulunan başlıca özellikler şunlardır:



\- Kitap Ekleme  

&nbsp; Admin, kitap adı, yazar adı, sayfa sayısı, yayınevi ve stok bilgilerini girerek sisteme yeni kitap ekleyebilir.



\- Kişi Ekleme  

&nbsp; Kişi adı, soyadı, TC kimlik numarası, telefon bilgisi ve rol bilgisi girilerek yeni kişi kaydı yapılabilir. Bu aşamada kişinin personel veya kullanıcı olduğu belirlenebilir.



\- Arama ve Silme  

&nbsp; Sistemde kayıtlı kitaplar ve kişiler üzerinde arama yapılabilir. İstenilen kayıtlar sistemden silinebilir.



\- Listeler  

&nbsp; Admin panelinde:

&nbsp; - Kütüphanede bulunan tüm kitapların listesi

&nbsp; - Sistemde kayıtlı tüm personellerin listesi

&nbsp; - Sistemde kayıtlı tüm kullanıcıların listesi

&nbsp; görüntülenebilmektedir.



--------------------------------------------------



Kullanıcı Paneli



Kullanıcı panelinde, kullanıcılar kütüphanede bulunan kitapları görüntüleyebilir ve ödünç alma işlemlerini gerçekleştirebilir.



Kullanıcı panelinde bulunan başlıca özellikler şunlardır:



\- Kitapları Görüntüleme  

&nbsp; Kullanıcı, kütüphanede bulunan tüm kitapları liste halinde görebilir.



\- Arama ve Filtreleme  

&nbsp; Sağ tarafta bulunan arama alanı ile kitaplar filtrelenebilir. Arama sonucunda stokta bulunan kitaplar görüntülenir.



\- Kitap Ödünç Alma  

&nbsp; Arama sonucunda stokta bulunan bir kitap için “Ödünç Al” butonuna basılarak kitap ödünç alınabilir.



\- Sahip Olunan Kitaplar  

&nbsp; Kullanıcının ödünç aldığı tüm kitaplar bu bölümde listelenir. Her kitap için son teslim tarihi görüntülenir.



\- Ödünç Süresi Uzatma  

&nbsp; Sahip olunan kitaplar listesinden bir kitap seçilerek ödünç süresi uzatılabilir ve son teslim tarihi ileri alınabilir.



\- Kitap İade  

&nbsp; Kullanıcı, ödünç aldığı kitabı iade butonuna basarak sisteme geri verebilir.



Stok durumu sıfır olan veya tüm kopyaları ödünç alınmış kitaplar, kullanıcı tarafında mevcut olarak görüntülenmez.



--------------------------------------------------



Notlar



Bu sistem, kütüphane yönetimini kolaylaştırmak amacıyla geliştirilmiştir.  

Admin ve kullanıcı işlemleri birbirinden tamamen ayrılmıştır.  

Tüm işlemler sistem üzerinden kontrollü bir şekilde gerçekleştirilmektedir.




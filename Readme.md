# Akıllı Kampüs Duyuru ve Bildirim Yönetim Sistemi

> BİL 3204 - Yazılım Mimari ve Tasarımı | Final Ödevi  
> Bakırçay Üniversitesi

---

## Proje Hakkında

Bu proje, üniversite kampüsünde duyuru ve bildirim yönetimini sağlayan bir web uygulamasıdır. Yöneticiler sisteme duyuru ekler, hedef kitleyi ve bildirim kanalını belirler. Öğrenci ve öğretmenler kendilerine iletilen duyuruları ve bildirimleri kendi panellerinde görüntüler.

Sistem; **Observer Pattern**, **Factory Pattern** ve **Singleton Pattern** kullanılarak katmanlı mimari üzerine geliştirilmiştir.

---

## Kullanılan Teknolojiler

- **Backend:** C# — ASP.NET Core Web API (.NET 10)
- **Veritabanı:** SQLite + Entity Framework Core
- **Frontend:** HTML, CSS, JavaScript
- **Kimlik Doğrulama:** JWT (JSON Web Token)
- **Geliştirme Ortamı:** Visual Studio Code

---

## Kurulum

### Gereksinimler

Bilgisayarınızda aşağıdakilerin kurulu olması gerekmektedir:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Visual Studio Code](https://code.visualstudio.com/)
- VS Code C# Dev Kit extension

### Adımlar

**1. Repoyu klonlayın:**

```bash
git clone https://github.com/kullanici-adi/KampusDuyuruSistemi.git
cd KampusDuyuruSistemi
```

**2. Proje bağımlılıklarını yükleyin:**

```bash
dotnet restore
```

**3. Veritabanını oluşturun:**

```bash
dotnet ef database update
```

**4. Uygulamayı çalıştırın:**

```bash
dotnet run
```

**5. Tarayıcıda açın:**

```
http://localhost:5127/login.html
```

---

## Kullanım

### İlk Kurulum — Kullanıcı Oluşturma

Uygulama ilk açıldığında veritabanı boştur. Aşağıdaki sırayla kullanıcı oluşturun:

1. `http://localhost:5127/login.html` adresini açın
2. **Kayıt Ol** linkine tıklayın
3. Ad soyad, kullanıcı türü, e-posta ve şifre girerek kayıt olun
4. En az bir **Yönetici**, bir **Öğrenci** ve bir **Öğretmen** oluşturun

### Giriş Yapma

Kayıt olduktan sonra e-posta ve şifrenizle giriş yapın. Sistem kullanıcı rolüne göre otomatik olarak ilgili paneli açar:

| Rol | Yönlendirme |
|---|---|
| Yönetici | admin.html |
| Öğretmen | teacher.html |
| Öğrenci | student.html |

Yanlış e-posta veya şifre girilirse **"Kullanıcı bulunamadı. Lütfen kayıt olunuz."** mesajı görüntülenir.

### Yönetici Paneli

Yönetici panelinde üç sekme bulunur:

**Duyuru Oluştur sekmesi:**
- Duyuru türü seçilir: Sınav, Etkinlik, Yemekhane, Kütüphane
- Başlık ve içerik girilir
- Hedef kitle seçilir: Öğrenciler, Öğretmenler veya her ikisi
- Bildirim kanalı seçilir: E-posta veya SMS
- Duyuru Yayınla butonuna basılır

**Geçmiş Duyurular sekmesi:**
- Tüm duyurular listelenir
- Her duyuruda tür, hedef kitle ve bildirim kanalı görüntülenir

**Kullanıcılar sekmesi:**
- Sisteme kayıtlı tüm kullanıcılar listelenir
- Her kullanıcının adı, e-postası ve rolü görüntülenir

### Öğrenci Paneli

**Bildirimler sekmesi:**
- Öğrenciye iletilen en son duyuru gösterilir
- Bildirimin e-posta mı SMS mi olduğu belirtilir

**Tüm Duyurular sekmesi:**
- Öğrenciye iletilen tüm duyurular listelenir
- Her duyuruda tür ve bildirim kanalı görüntülenir

### Öğretmen Paneli

**Bildirimler sekmesi:**
- Öğretmene iletilen en son duyuru gösterilir
- Bildirimin e-posta mı SMS mi olduğu belirtilir

**Tüm Duyurular sekmesi:**
- Öğretmene iletilen tüm duyurular listelenir
- Her duyuruda tür ve bildirim kanalı görüntülenir

---

## Duyuru Türleri

| Tür | Açıklama |
|---|---|
| Sınav | Sınav tarihi değişikliği, sınav duyurusu |
| Etkinlik | Seminer, toplantı, etkinlik duyurusu |
| Yemekhane | Günlük menü güncellemesi |
| Kütüphane | Çalışma saati değişikliği |

---

## Bildirim Kanalları

| Kanal | Açıklama |
|---|---|
| E-posta | Email bildirimi gönderilir |
| SMS | SMS bildirimi gönderilir |

> Gerçek e-posta veya SMS gönderimi yapılmamaktadır. Bildirimler uygulama terminaline ve kullanıcı panellerine yansıtılmaktadır.

---

## Tasarım Desenleri

### Observer Pattern
Duyuru yayınlandığında ilgili kullanıcıların otomatik olarak bilgilendirilmesi için kullanılmıştır. `AnnouncementPublisher` duyuruyu yayınlar, `Student` ve `Teacher` sınıfları `IObserver` interface'ini implement ederek bildirimi alır.

### Factory Pattern
Duyuru ve bildirim nesnelerinin merkezi olarak oluşturulması için kullanılmıştır. `AnnouncementFactory` duyuru türüne göre, `NotificationFactory` bildirim kanalına göre uygun nesneyi üretir.

### Singleton Pattern
`Logger` ve `ApplicationSettings` sınıfları Singleton olarak tasarlanmıştır. Sistemde bu sınıfların yalnızca tek bir örneği bulunur ve her yerden aynı örneğe erişilir.

---

## Proje Yapısı

```
KampusDuyuruSistemi/
├── Domain/                     # Interface'ler ve temel sınıflar
├── Application/                # İş mantığı ve tasarım desenleri
├── Infrastructure/             # Veritabanı katmanı
├── Controllers/                # API endpoint'leri
├── wwwroot/                    # Web arayüzü
├── Program.cs                  # Uygulama başlangıcı
└── appsettings.json            # Konfigürasyon
```

---

## Veritabanı Sıfırlama

Veritabanını temizleyip yeniden başlamak için:

```bash
dotnet ef database drop --force
dotnet ef database update
dotnet run
```

---

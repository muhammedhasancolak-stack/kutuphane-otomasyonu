# Kütüphane Otomasyonu / Library Automation

**[Türkçe](#türkçe) | [English](#english)**

---

## Türkçe

### Proje Tanımı
C# ve Windows Forms ile geliştirilmiş, SQLite veritabanı kullanan bir kütüphane otomasyon uygulamasıdır. Nesne Yönelimli Programlama dersi proje ödevi olarak hazırlanmıştır; sınıf, nesne ve kurucu fonksiyon (constructor) kullanımı esas alınmıştır.

### Özellikler
- **Kitap İşlemleri:** Kitap ekleme, silme, güncelleme ve arama (kitap adı, yazar, yayınevi, ISBN)
- **Üye İşlemleri:** Üye kaydı, güncelleme, silme ve arama (ad, soyad, telefon, e-posta)
- **Ödünç İşlemleri:** Kitap ödünç verme ve iade alma
  - Ödünç verildiğinde stok 1 azalır, iade alındığında 1 artar
  - Stokta olmayan kitap ödünç verilemez
  - Aynı üye, iade etmediği bir kitabı tekrar alamaz
- **Raporlar:**
  - Filtreleme: tarih aralığı, üye, durum (üyede / iade edildi / gecikmiş), kitap veya yazar adı
  - En çok ödünç alınan kitaplar listesi
- Ödünçte olan kitap ve elinde kitap bulunan üye silinemez
- Türkçe karakterlerde büyük/küçük harfe duyarsız arama

### Ekran Görüntüleri
> Görsellerdeki kitap, üye ve ödünç kayıtları örnek verilerdir.

**Ana Menü**

![Ana Menü](screenshots/01-ana-menu.png)

**Kitap İşlemleri**

![Kitap İşlemleri](screenshots/02-kitap-islemleri.png)

**Kitap Arama** ("orwell" araması)

![Kitap Arama](screenshots/03-kitap-arama.png)

**Üye İşlemleri**

![Üye İşlemleri](screenshots/04-uye-islemleri.png)

**Ödünç İşlemleri**

![Ödünç İşlemleri](screenshots/05-odunc-islemleri.png)

**Ödünç Verme**

![Ödünç Verme](screenshots/06-odunc-verildi.png)

**Raporlar** (filtreli ödünç listesi ve en çok ödünç alınan kitaplar)

![Raporlar](screenshots/07-raporlar.png)

**Rapor: Gecikmiş Kitaplar**

![Gecikmiş Kitaplar](screenshots/08-rapor-gecikmis.png)

### Kullanılan Teknolojiler
- C#
- Windows Forms
- .NET 8
- SQLite (`Microsoft.Data.Sqlite`)

### Kurulum ve Çalıştırma
**Gereksinimler:** Windows, Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü) veya .NET 8 SDK

1. Depoyu klonlayın:
   ```
   git clone https://github.com/muhammedhasancolak-stack/kutuphane-otomasyonu.git
   ```
2. `KutuphaneOtomasyonu.sln` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın. NuGet paketleri otomatik olarak yüklenir.

Komut satırından çalıştırmak için:
```
dotnet run --project KutuphaneOtomasyonu
```

Veritabanı dosyası (`kutuphane.db`) ilk çalıştırmada program klasöründe otomatik oluşturulur; ayrıca kurulum gerekmez.

### Proje Yapısı
```
KutuphaneOtomasyonu/
├── Models/              Tablolardaki kayıtları temsil eden sınıflar
│   ├── Kitap.cs
│   ├── Uye.cs
│   └── Odunc.cs
├── Veri/                Veritabanı işlemleri
│   ├── Veritabani.cs        Bağlantı ve tabloların oluşturulması
│   ├── KitapIslemleri.cs
│   ├── UyeIslemleri.cs
│   ├── OduncIslemleri.cs
│   └── RaporIslemleri.cs
├── Formlar/             Arayüz (5 form)
│   ├── AnaForm.cs           Ana menü
│   ├── KitapForm.cs
│   ├── UyeForm.cs
│   ├── OduncForm.cs
│   └── RaporForm.cs
└── Program.cs
```

**Sınıflar ve kurucular:**
- `Kitap`, `Uye` ve `Odunc` sınıflarında birden fazla kurucu vardır; kurucular birbirini `: this(...)` ile çağırır (constructor chaining).
- `Odunc` kurucusu, son teslim tarihinin ödünç tarihinden önce olmasını engeller.
- `Veritabani` nesnesi oluşturulduğunda kurucu, veritabanı dosyasını ve tabloları hazırlar.
- İşlem sınıfları (`KitapIslemleri` vb.) ve formlar, `Veritabani` nesnesini kurucuları üzerinden alır.

### Veritabanı
| Tablo | Alanlar |
|---|---|
| **Kitaplar** | Id, Ad, Yazar, Yayinevi, Isbn, BasimYili, Stok |
| **Uyeler** | Id, Ad, Soyad, Telefon, Eposta, KayitTarihi |
| **Oduncler** | Id, KitapId, UyeId, OduncTarihi, SonTeslimTarihi, IadeTarihi |

`Oduncler` tablosu, `KitapId` ve `UyeId` alanları ile `Kitaplar` ve `Uyeler` tablolarına bağlıdır (FOREIGN KEY). `IadeTarihi` boş ise kitap henüz iade edilmemiştir.

---

## English

### About
A library automation application built with C# and Windows Forms, using an SQLite database. It was prepared as a project assignment for an Object-Oriented Programming course, with a focus on classes, objects and constructors.

### Features
- **Book Management:** Add, delete, update and search books (title, author, publisher, ISBN)
- **Member Management:** Register, update, delete and search members (first name, last name, phone, e-mail)
- **Loan Management:** Lend books and process returns
  - Stock decreases by 1 when a book is lent and increases by 1 when it is returned
  - Books that are out of stock cannot be lent
  - A member cannot borrow the same book again before returning it
- **Reports:**
  - Filtering: date range, member, status (on loan / returned / overdue), book title or author
  - Most borrowed books list
- Books currently on loan and members with unreturned books cannot be deleted
- Case-insensitive search that handles Turkish characters

### Screenshots
> The book, member and loan records in the screenshots are sample data.

**Main Menu**

![Main Menu](screenshots/01-ana-menu.png)

**Book Management**

![Book Management](screenshots/02-kitap-islemleri.png)

**Book Search** (searching "orwell")

![Book Search](screenshots/03-kitap-arama.png)

**Member Management**

![Member Management](screenshots/04-uye-islemleri.png)

**Loan Management**

![Loan Management](screenshots/05-odunc-islemleri.png)

**Lending a Book**

![Lending a Book](screenshots/06-odunc-verildi.png)

**Reports** (filtered loan list and most borrowed books)

![Reports](screenshots/07-raporlar.png)

**Report: Overdue Books**

![Overdue Books](screenshots/08-rapor-gecikmis.png)

### Technologies
- C#
- Windows Forms
- .NET 8
- SQLite (`Microsoft.Data.Sqlite`)

### Installation and Running
**Requirements:** Windows, Visual Studio 2022 (".NET desktop development" workload) or .NET 8 SDK

1. Clone the repository:
   ```
   git clone https://github.com/muhammedhasancolak-stack/kutuphane-otomasyonu.git
   ```
2. Open `KutuphaneOtomasyonu.sln` in Visual Studio.
3. Press **F5** to run. NuGet packages are restored automatically.

To run from the command line:
```
dotnet run --project KutuphaneOtomasyonu
```

The database file (`kutuphane.db`) is created automatically in the program folder on first run; no separate setup is needed.

### Project Structure
```
KutuphaneOtomasyonu/
├── Models/              Classes representing table records
│   ├── Kitap.cs             Book
│   ├── Uye.cs               Member
│   └── Odunc.cs             Loan
├── Veri/                Database operations
│   ├── Veritabani.cs        Connection and table creation
│   ├── KitapIslemleri.cs    Book operations
│   ├── UyeIslemleri.cs      Member operations
│   ├── OduncIslemleri.cs    Loan operations
│   └── RaporIslemleri.cs    Reports
├── Formlar/             User interface (5 forms)
│   ├── AnaForm.cs           Main menu
│   ├── KitapForm.cs         Books
│   ├── UyeForm.cs           Members
│   ├── OduncForm.cs         Loans
│   └── RaporForm.cs         Reports
└── Program.cs
```

**Classes and constructors:**
- `Kitap`, `Uye` and `Odunc` have multiple constructors that call each other with `: this(...)` (constructor chaining).
- The `Odunc` constructor prevents a due date earlier than the loan date.
- When a `Veritabani` object is created, its constructor prepares the database file and tables.
- Operation classes (`KitapIslemleri`, etc.) and forms receive the `Veritabani` object through their constructors.

### Database
| Table | Columns |
|---|---|
| **Kitaplar** (Books) | Id, Ad, Yazar, Yayinevi, Isbn, BasimYili, Stok |
| **Uyeler** (Members) | Id, Ad, Soyad, Telefon, Eposta, KayitTarihi |
| **Oduncler** (Loans) | Id, KitapId, UyeId, OduncTarihi, SonTeslimTarihi, IadeTarihi |

The `Oduncler` table references `Kitaplar` and `Uyeler` through `KitapId` and `UyeId` (FOREIGN KEY). An empty `IadeTarihi` means the book has not been returned yet.

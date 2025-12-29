# ContactCase – İletişim Formu (ASP.NET Core MVC + MSSQL)

## Gereksinimler
- .NET SDK 8/10
- MSSQL (Express / LocalDB / kurumsal instance)
- EF Core CLI (global): `dotnet tool update --global dotnet-ef` (yüklü değilse)

## Kurulum & Çalıştırma
1) Depo kökünde (bu klasör):  
   ```bash
   dotnet restore
   dotnet ef database update   # ContactForms tablosu oluşur
   dotnet run
   ```
2) Tarayıcıda konsoldaki adresi açın (örn. http://localhost:5067). Varsayılan rota `ContactForms/Create` → direkt form sayfası.
3) Kayıtlar MSSQL’de `dbo.ContactForms` tablosuna düşer. SSMS: ContactCaseDb > Tables > dbo.ContactForms > Select Top 1000 Rows.

## Yapı
- Domain/Entities/ContactForm.cs — Entity + validation.
- Infrastructure/Persistence/ApplicationDbContext.cs — EF Core DbContext.
- Controllers/ContactFormsController.cs — Form submit + liste.
- Views/ContactForms — Create/Index/Success; layout sade.
- appsettings.json — Connection string şablonu (`Server=localhost\\SQLEXPRESS;Database=ContactCaseDb;...`). Gerçek credential bırakma.
- Migrations/ — InitialCreate ile tablo şeması hazır (tekrarlanabilir kurulum).

## SQL Script (opsiyonel)
 Örnek minimal CREATE:
```sql
CREATE TABLE [dbo].[ContactForms](
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [FullName] NVARCHAR(100) NOT NULL,
    [Phone] NVARCHAR(20) NOT NULL,
    [Email] NVARCHAR(150) NOT NULL,
    [Department] INT NOT NULL,
    [Message] NVARCHAR(1000) NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL
);
```

## Notlar
- Liste sayfası (Index) kasıtlı bırakıldı; test eden kişi uygulama içinden kayıtları görebilsin diye.
- appsettings.Development.json boş bırakıldı; sadece yerel log seviyesi var.
- Bin/obj gitignore’da, sadece kod + migration teslim edilir.

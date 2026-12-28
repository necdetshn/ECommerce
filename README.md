# ECommerce

ASP.NET Core MVC ile geliştirdiğim e-ticaret uygulaması. Projede sepet ve sipariş yönetimi, iyzico ile ödeme ve iade, dijital cüzdan ve indirim kuponları üzerinde çalıştım.

## Sipariş iptalinde neler değişiyor?

Bir siparişin iptali, sipariş durumunun yanı sıra stok ve kullanıcı bakiyesini de etkiliyor. İptal akışında aşağıdaki iş kurallarını uyguladım.

| Adım | Uygulamanın davranışı |
| --- | --- |
| Yetki kontrolü | İptal talebini gönderen kullanıcının sipariş sahibi olup olmadığını kontrol eder. |
| Para iadesi | Kartla ödenen tutar için iyzico iade işlemini başlatır. |
| Stok | İptal edilen ürünlerin adetlerini stoğa geri ekler. |
| Dijital cüzdan | Siparişte kullanılan cüzdan tutarını bakiyeye geri yansıtır. |
| İndirim kuponu | Kullanılan kuponun kullanım hakkını günceller. |

## Teknolojiler

- **Uygulama** — C#, ASP.NET Core MVC, Razor, JavaScript ve jQuery
- **Veri erişimi** — Entity Framework Core, LINQ ve SQL Server
- **Ödeme** — iyzico entegrasyonu
- **Arayüz** — HTML ve CSS

## Kodu incelemek için

- [Controllers](./Controllers) — İsteklerin karşılanması ve sipariş akışları
- [Services](./Services) — Servisler ve ödeme entegrasyonu
- [Models](./Models) — Veri modelleri
- [Areas/Admin](./Areas/Admin) — Yönetim paneli
- [Migrations](./Migrations) — Veri tabanı şemasındaki değişiklikler

## Devam eden çalışma

[n-tier-architecture](https://github.com/necdetshn/ECommerce/tree/n-tier-architecture) dalında uygulamayı çok katmanlı mimariye taşıyorum. Amacım, arayüzden gelen istekleri, iş kurallarını ve veri erişimini ayrı katmanlarda yönetmek.

## Yerel geliştirme

.NET 10 SDK ve SQL Server gerekir. Uygulamanın bağlantı dizesini yerel SQL Server örneğine göre yapılandırın. Ödeme ve e-posta ayarlarında kendi test bilgilerinizi kullanın. Gizli anahtarları ve parolaları sürüm kontrolünün dışında tutun.

Proje dizininde bağımlılıkları yüklemek ve projeyi derlemek için aşağıdaki komutları çalıştırın.

```bash
dotnet restore dotnet-Eticaret.csproj
dotnet build dotnet-Eticaret.csproj
```

Boş bir yerel geliştirme veri tabanında mevcut migration dosyalarını uygulamak için EF Core komut satırı aracını kullanın. Bağlantı dizesinin doğru veri tabanını gösterdiğini kontrol edin.

```bash
dotnet ef database update --project dotnet-Eticaret.csproj
dotnet run --project dotnet-Eticaret.csproj
```

Ödeme ve iade akışlarını iyzico test ortamında, test kartlarıyla inceleyin.

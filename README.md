# CommerceFlow (C# N-Tier Console UI)

Bu depo, C# ve **Entity Framework Core** kullanılarak **N Katmanlı Mimari** yaklaşımıyla geliştirilmiş **CommerceFlow** ürün, kategori, müşteri ve sipariş yönetim konsol uygulamasını içerir.

## Ekran Görüntüleri

![alt text](image.png)
![alt text](image-1.png)
![alt text](image-2.png)
![alt text](image-3.png)
![alt text](image-4.png)
![alt text](image-5.png)

## Proje Yapısı

```text
Solution1/
├── CommerceFlow/                 # Console UI (Menüler, Ekranlar, Yardımcılar)
│   ├── Helpers/
│   │   └── ConsoleDesign.cs
│   ├── Menus/
│   │   ├── MainMenu.cs
│   │   ├── CategoryMenu.cs
│   │   ├── CustomerMenu.cs
│   │   ├── OrderMenu.cs
│   │   ├── ProductMenu.cs
│   │   └── ReportMenu.cs
│   ├── Screens/
│   │   ├── CategoryScreens.cs
│   │   ├── CustomerScreens.cs
│   │   ├── OrderScreens.cs
│   │   ├── ProductScreen.cs
│   │   └── ReportScreens.cs
│   └── Program.cs
├── CommerceFlow.Business/         # İş Katmanı (Abstract Servisler & Concrete Manager Sınıfları)
│   ├── Abstract/
│   └── Concrete/
├── CommerceFlow.DataAccess/       # Veri Erişim Katmanı (DbContext, Repository Arayüzleri, Migrations)
│   ├── Context/
│   │   └── CommerceFlowContext.cs
│   ├── Interfaces/
│   │   └── IGenericRepository.cs
│   └── Migrations/
└── CommerceFlow.Entities/         # Varlık (Entity) Katmanı
```

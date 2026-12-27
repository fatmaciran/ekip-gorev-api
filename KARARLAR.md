# Kararlar

## 1. İş kuralları `TaskItem` sınıfının içinde

- **Karar:** Durum sırası, açık alt görev, aktif görev sınırı ve yetki kuralları `TaskItem` içindeki `ChangeStatus`, `AssignTo` ve `AddSubTask` metotlarında. Alanların `set`'leri dışarıya kapalı. Servisler yalnızca veriyi getirir, metodu çağırır ve kaydeder.
- **Neden:** Aktif görev sınırı iki ayrı yoldan aşılabiliyor: görevi başlatarak ve atanan kişiyi değiştirerek. Kural tek yerde durunca iki yol da aynı denetimden geçiyor; durumu denetimsiz değiştirecek başka bir yol da yok. Kurallar veritabanı olmadan test edilebiliyor.
- **Alternatif:** Kuralları servislere ya da controller'lara yazmak.
- **Bedeli:** Görev, sahibinin kaç aktif görevi olduğunu kendisi bilemez. Bu sayıyı servis hesaplayıp parametre olarak veriyor; yanlış sayı verilirse kural da yanlış çalışır. Bu yüzden sınır API üzerinden de test ediliyor.

## 2. İsteği yapan kullanıcı `X-User-Id` başlığında

- **Karar:** Kullanıcı Id'si her istekte başlıkla gelir. `CurrentUserMiddleware` kullanıcıyı veritabanından bulur, bulamazsa isteği 401 ile reddeder.
- **Neden:** Giriş ekranı ve JWT istenmiyor. Başlık bütün istek türlerinde aynı çalışıyor ve istek gövdesine karışmıyor. Swagger'da bir kez girmek yetiyor. Rol istekten değil veritabanından okunduğu için kimse kendini istekte yönetici ilan edemiyor.
- **Alternatif:** Id'yi sorgu parametresi veya gövde alanı olarak almak; JWT kullanmak.
- **Bedeli:** Güvenli değil: isteyen başkasının Id'sini yazabilir. Gerçek kullanımda middleware'in yerini bir kimlik doğrulama çözümü almalı; servisler yalnızca `CurrentUser`'ı gördüğü için değişmez.

## 3. SQLite ve Entity Framework Core

- **Karar:** Veriler tek bir SQLite dosyasında. Tablolar ve hazır kullanıcılar, uygulama açılırken çalışan migration'larla oluşuyor.
- **Neden:** Proje temiz bir bilgisayarda yalnızca .NET SDK ile çalışmalı. SQLite sunucu, Docker veya bağlantı şifresi istemiyor. Testler de taklit bir veritabanı yerine aynı SQLite'ı kullanıyor.
- **Alternatif:** Docker ile PostgreSQL veya SQL Server.
- **Bedeli:** SQLite'ta aynı anda tek yazma yapılabilir. Dört kişilik ekip için yeterli; çok sayıda eşzamanlı yazma olsaydı PostgreSQL seçerdim. O zaman rapordaki `julianday` ifadesi ve eşzamanlılık çözümü de değişirdi.

## 4. Başlama ve bitiş zamanı görevin üzerinde de tutuluyor

- **Karar:** Her durum değişikliği `StatusChanges` tablosuna yazılıyor. Ayrıca `Tasks` tablosunda `StartedAt` ve `CompletedAt` sütunları var.
- **Neden:** Rapor ortalama süreyi istiyor. Bu sütunlar olmasa her görev için geçmiş tablosundan iki satır bulup eşleştirmek gerekirdi. Görevler geri taşınamadığı için her iki an da en fazla bir kez yaşanıyor, yani tek sütun yetiyor.
- **Alternatif:** Süreyi yalnızca `StatusChanges` üzerinden hesaplamak.
- **Bedeli:** Aynı bilgi iki yerde. İkisi de yalnızca `ChangeStatus` içinde, aynı kayıt işleminde yazıldığı için ayrışmıyorlar; ama ileride görevi geri taşıma özelliği gelirse bu tasarım yeniden düşünülmeli.

## 5. Tek proje, az katman

- **Karar:** API tek bir proje; düzen klasörlerle sağlanıyor. Servisler `AppDbContext`'i doğrudan kullanıyor. Repository, MediatR, AutoMapper ve servis arayüzleri bilerek yok.
- **Neden:** Uygulamada bir ana varlık ve birkaç senaryo var. `DbContext` zaten sorgu ve kayıt işini soyutluyor; testler gerçek SQLite kullandığı için taklit nesneye, dolayısıyla arayüze ihtiyaç yok. Bir isteği controller → servis → `TaskItem` olarak üç adımda izlemek mümkün.
- **Alternatif:** Domain, Application ve Infrastructure için ayrı projelerle Clean Architecture.
- **Bedeli:** Katman sınırlarını derleyici denetlemiyor. Örneğin `Domain` klasöründen `Data`'ya erişmek mümkün; bunu dikkatle önlemek gerekiyor.

---

## İş yükü raporu

**Sorgu:** `WorkloadReportService` tek bir SQL sorgusu çalıştırır. `Users` tablosundan başlayıp `Tasks`'e `LEFT JOIN` yaptığı için görevi olmayan kullanıcılar da listede kalır. Üç değer, tek geçişte `CASE` içeren `COUNT` ve `AVG` ile hesaplanır. Ham SQL kullandım çünkü EF Core, SQLite'ta iki tarih farkının ortalamasını SQL'e çeviremiyor; alternatifi görevleri belleğe çekip C#'ta hesaplamaktı.

**İndeks:** `IX_Tasks_Workload (AssigneeId, Status, DueDate, StartedAt, CompletedAt)`. Sorgunun okuduğu bütün sütunları içerdiği için SQLite görev tablosuna gitmiyor; `EXPLAIN QUERY PLAN` çıktısı `USING COVERING INDEX` gösteriyor. İlk iki sütunu aktif görev sayımına da yarıyor. Bedeli, her görev yazımında güncellenen geniş bir indeks.

**Ölçüm:** `seed 10000` ile oluşan veri, Release derlemesi, geliştirme bilgisayarım, medyan:

| | Yalnızca `AssigneeId` indeksi | `IX_Tasks_Workload` |
|---|---|---|
| Sorgu | 2,6 ms | 1,5 ms |
| HTTP isteği | 5,1 ms | 3,7 ms |

Bu hacimde standart indeks de yeterliydi; yeni indeks süreyi biraz daha düşürüyor. Uygulama açıldıktan sonraki ilk istek, EF Core'un hazırlığı nedeniyle yaklaşık 0,2 saniye sürüyor.

## Düşünme sorusu: aynı anda başlatılan iki görev

**1. Benim kodumda ne olur?** Yalnızca biri başarılı olur, diğeri 409 `active_task_limit_reached` alır. "Aktif görevleri say, sınırı denetle, kaydet" adımları tek bir transaction içinde ve bu transaction SQLite'ta `BEGIN IMMEDIATE` ile açılıyor. Yazma kilidi sayımdan önce alındığı için ikinci istek bekler ve saydığında birincinin başlattığı görevi de görür.

**2. Sınırın aşılmasını nasıl önledim?** İlk hâlinde transaction yoktu. Aynı anda 10 görev başlatan bir test yazdım ve sınırın gerçekten aşıldığını gördüm. Ardından `AppDbContext.BeginWriteTransactionAsync` metodunu ekleyip durum değiştirme, atama ve alt görev ekleme işlemlerinde kullandım. PostgreSQL gibi aynı anda birden çok yazmaya izin veren bir veritabanında bu yetmezdi; orada atanan kullanıcının satırını `SELECT ... FOR UPDATE` ile kilitlerdim.

## Ek özellikler

- **Eşzamanlılık koruması:** Yukarıdaki çözüm kodlandı ve `ConcurrencyTests` ile sınanıyor. Kazancı, 3 görev sınırının yalnızca tek tek gelen isteklerde değil, her durumda geçerli olması. Bedeli, bu işlemlerin sıraya girmesi.
- **GitHub Actions:** Her gönderimde testler boş bir Linux makinesinde çalışır. Windows'ta geliştirdiğim projenin temiz bir bilgisayarda ve başka bir işletim sisteminde de yalnızca .NET SDK ile derlendiğini gösteriyor.

## Belgede belirtilmeyen durumlar

- **Atanan kişiyi herkes değiştirebilir.** Belge güncellemeyi bütün kullanıcılara açıyor. Bunun sonucu olarak bir üye, görevi önce kendine atayıp sonra ilerletebilir. Belgeye uymak için bunu engellemedim.
- **Tamamlanmış göreve alt görev eklenemez.** Aksi hâlde Done durumunda açık alt görevi olan bir görev oluşurdu.
- **Alt görev tamamlama geri alınamaz**; ikinci kez tamamlamak hata vermez, sonuç değişmez.
- **Son tarih gün olarak tutulur.** Görev, son tarihinin ertesi günü gecikmiş sayılır. Gün değişimi UTC'ye göredir, yani Türkiye'de saat 03.00'te olur. Geçmiş bir son tarih girilebilir.
- **Görev silinince geçmişi de silinir.** Silinen görevler rapora da girmez.
- **Rapor, görevi şu an atanmış kişiye sayar.** Tamamlanmış bir görev başkasına atanırsa süresi yeni kişinin ortalamasına geçer.
- **Tanınmayan alanlar reddedilir.** Görev güncellerken `status` gönderen istemci, alan sessizce yok sayılmak yerine 400 alır.

# Ekip Görev API'si

Küçük bir yazılım ekibinin görevlerini takip ettiği REST API. Görevler To Do → In Progress → Done sırasıyla ilerler; API bu akışın kurallarını uygular ve ekibin iş yükünü raporlar.

C# / .NET 8 Web API, Entity Framework Core ve SQLite kullanır. Tasarım kararları ve nedenleri: [KARARLAR.md](KARARLAR.md)

> .NET'i ilk kez bu projede kullandım.

## Kurulum

Gereken tek şey [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). Veritabanı sunucusu gerekmez.

```
git clone https://github.com/fatmaciran/ekip-gorev-api.git
cd ekip-gorev-api
```

## Çalıştırma

```
dotnet run --project src/EkipGorev.Api
```

Swagger sayfası: http://localhost:5283/swagger

Veritabanı (`src/EkipGorev.Api/ekipgorev.db`) ve hazır kullanıcılar ilk açılışta oluşur. Sıfırdan başlamak için uygulamayı durdurup adı `ekipgorev.db` ile başlayan dosyaları silmek yeterlidir.

## Farklı kullanıcılarla istek atma

Her istekte, isteği yapan kullanıcının Id değeri `X-User-Id` başlığında gönderilir.

| Id | Kullanıcı | Rol |
|---|---|---|
| 1 | Ayşe | Yönetici |
| 2 | Mehmet | Üye |
| 3 | Zeynep | Üye |
| 4 | Can | Üye |

- **Swagger:** Sağ üstteki **Authorize** düğmesine Id değerini yazın. Kullanıcı değiştirmek için aynı yerden **Logout** deyip yeni değeri girin.
- **.http dosyası:** [EkipGorev.http](EkipGorev.http) bütün kuralları sırayla deneyen hazır istekler içerir.
- **curl:** `curl -H "X-User-Id: 2" http://localhost:5283/api/tasks`

Başlık yoksa, sayı değilse veya kullanıcı bulunamazsa istek 401 ile reddedilir.

## Testler

```
dotnet test
```

İş kuralları hem doğrudan görev nesnesi üzerinde hem de API üzerinden, gerçek bir SQLite dosyasıyla sınanır.

## Örnek veri

```
dotnet run --project src/EkipGorev.Api -- seed 10000
```

Var olan verilere 10.000 rastgele görev ekler ve kapanır. Sayı yazılmazsa 10.000 kullanılır.

## Adresler

| Yöntem | Adres | Açıklama |
|---|---|---|
| GET | `/api/users` | Kullanıcılar |
| GET | `/api/tasks?status=&assigneeId=&page=1&pageSize=20` | Sayfalı ve filtrelenebilir görev listesi |
| POST | `/api/tasks` | Görev oluşturma |
| GET | `/api/tasks/{id}` | Görev ve alt görevleri |
| PUT | `/api/tasks/{id}` | Görev bilgilerini ve atanan kişiyi güncelleme |
| DELETE | `/api/tasks/{id}` | Görev silme |
| PATCH | `/api/tasks/{id}/status` | Durum değiştirme |
| GET | `/api/tasks/{id}/status-changes` | Durum geçmişi |
| POST | `/api/tasks/{id}/subtasks` | Alt görev ekleme |
| POST | `/api/tasks/{id}/subtasks/{subTaskId}/complete` | Alt görevi tamamlama |
| GET | `/api/reports/workload` | İş yükü raporu |

Durum değerleri `ToDo`, `InProgress`, `Done`; öncelik değerleri `Low`, `Medium`, `High`.

## Hata cevapları

Bütün hatalar aynı biçimdedir (`application/problem+json`). `code` programların, `detail` insanların okuması içindir:

```json
{
  "title": "Conflict",
  "status": 409,
  "detail": "Görev tamamlanamaz: 3 alt görevden 1 tanesi henüz tamamlanmadı.",
  "code": "open_subtasks"
}
```

| HTTP | `code` | Neden |
|---|---|---|
| 400 | `validation_failed` | Eksik veya geçersiz alan; ayrıntı `errors` içinde |
| 400 | `assignee_not_found` | Atanmak istenen kullanıcı yok |
| 401 | `user_not_specified`, `user_not_found` | İsteği yapan kullanıcı belirtilmemiş veya yok |
| 403 | `status_change_forbidden` | Durumu yalnızca atanan kişi veya yönetici değiştirebilir |
| 404 | `task_not_found`, `subtask_not_found` | Kayıt yok |
| 409 | `invalid_status_transition` | Adım atlama veya geri taşıma |
| 409 | `open_subtasks` | Tamamlanmamış alt görev var |
| 409 | `active_task_limit_reached` | Kişinin zaten 3 aktif görevi var |
| 409 | `task_already_done` | Tamamlanmış göreve alt görev eklenemez |

## Proje yapısı

```
src/EkipGorev.Api
├── Domain          Görev, alt görev, durum geçmişi ve iş kuralları
├── Data            DbContext, migration'lar, örnek veri
├── Services        Kullanım senaryoları ve iş yükü raporu
├── Contracts       İstek ve cevap modelleri
├── Controllers     HTTP adresleri
└── Infrastructure  Kullanıcı kimliği, hata biçimi, Swagger ayarı
tests/EkipGorev.Tests
```

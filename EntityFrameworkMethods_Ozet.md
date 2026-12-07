# Entity Framework & LINQ Metotları — Kısa Özet

> Örneklerde `context.Products`, `context.Categories`, `context.Orders` gibi tablolar kullanıldı.
> 🟢 = Veritabanında (SQL'e çevrilerek) çalışır · 🟡 = Bellekte (C# tarafında) çalışır / EF'de kısıtlı

---

## 1) Temel CRUD (Ekle - Bul - Sil - Güncelle)

| Metot | Ne işe yarar? | Örnek |
|---|---|---|
| **ToList** | Sorguyu çalıştırır, sonucu listeye çevirir | `context.Products.ToList()` |
| **Add** | Yeni kayıt ekler (SaveChanges ile kaydolur) | `context.Products.Add(product)` |
| **Find** | Primary Key (Id) ile kayıt bulur | `context.Products.Find(5)` |
| **Remove** | Kaydı siler | `context.Products.Remove(product)` |
| **Update** | Kaydı günceller | `context.Products.Update(product)` |
| **SaveChanges** | Yapılan değişiklikleri veritabanına yazar | `context.SaveChanges()` |
| **AddRange** | Birden fazla kaydı tek seferde ekler | `context.Products.AddRange(list)` |
| **Attach** | Var olan bir nesneyi context'e "takip et" diye bağlar | `context.Products.Attach(product)` |
| **AttachRange** | Birden fazla nesneyi bağlar | `context.Products.AttachRange(list)` |
| **Entry** | Bir nesnenin durumuna (Added, Modified...) erişir | `context.Entry(product).State = EntityState.Modified` |

## 2) Async (Asenkron) Versiyonlar

Sonuna **Async** eklenen metotlar aynı işi yapar ama uygulamayı bekletmez. `await` ile kullanılır.

| Metot | Örnek |
|---|---|
| **ToListAsync** | `await context.Products.ToListAsync()` |
| **AddAsync** | `await context.Products.AddAsync(product)` |
| **AddRangeAsync** | `await context.Products.AddRangeAsync(list)` |
| **FindAsync** | `await context.Products.FindAsync(5)` |
| **SaveChangesAsync** | `await context.SaveChangesAsync()` |
| **AnyAsync** | `await context.Products.AnyAsync(x => x.Stock == 0)` |
| **AllAsync** | `await context.Products.AllAsync(x => x.Price > 0)` |

## 3) Sayısal / Toplama İşlemleri (Aggregate)

| Metot | Ne işe yarar? | Örnek |
|---|---|---|
| **Count** | Kaç kayıt var | `context.Products.Count()` |
| **LongCount** | Count'un çok büyük sayılar (long) için olanı | `context.Orders.LongCount()` |
| **Min** | En küçük değer | `context.Products.Min(x => x.Price)` |
| **Max** | En büyük değer | `context.Products.Max(x => x.Price)` |
| **Sum** | Toplam | `context.Orders.Sum(x => x.TotalPrice)` |
| **Average** (Avg) | Ortalama | `context.Products.Average(x => x.Price)` |
| **Aggregate** 🟡 | Elemanları kendi kuralınla birleştirir | `names.Aggregate((a, b) => a + ", " + b)` |
| **CountBy** 🟡 (.NET 9) | Gruplara göre sayar | `products.CountBy(x => x.CategoryId)` |

## 4) Filtreleme ve Seçme

| Metot | Ne işe yarar? | Örnek |
|---|---|---|
| **Where** | Şarta uyanları getirir | `context.Products.Where(x => x.Stock < 10)` |
| **Select** | Sadece istenen alanları seçer | `context.Products.Select(x => x.Name)` |
| **Include** | İlişkili tabloyu da getirir (JOIN) | `context.Products.Include(x => x.Category)` |
| **Any** | Şarta uyan **en az bir** kayıt var mı? (true/false) | `context.Products.Any(x => x.Stock == 0)` |
| **All** | **Tüm** kayıtlar şarta uyuyor mu? | `context.Products.All(x => x.Price > 0)` |
| **Contains** | İçeriyor mu? (LIKE '%..%') | `Where(x => x.Name.Contains("kalem"))` |
| **StartsWith** | Şununla başlıyor mu? (LIKE '..%') | `Where(x => x.Name.StartsWith("A"))` |
| **EndsWith** | Şununla bitiyor mu? (LIKE '%..') | `Where(x => x.Name.EndsWith("set"))` |
| **Distinct** | Tekrar edenleri kaldırır | `context.Products.Select(x => x.Brand).Distinct()` |

## 5) Tek Kayıt Getirme

| Metot | Kayıt yoksa | Birden fazla varsa |
|---|---|---|
| **First** | ❌ Hata verir | İlkini getirir |
| **FirstOrDefault** | `null` döner | İlkini getirir |
| **SingleOrDefault** | `null` döner | ❌ Hata verir (tam 1 tane beklenir) |
| **Last** | ❌ Hata verir | Sonuncuyu getirir (önce OrderBy gerekir) |

```csharp
var p = context.Products.FirstOrDefault(x => x.Name == "Kalem");
```

## 6) Sıralama ve Sayfalama

| Metot | Ne işe yarar? | Örnek |
|---|---|---|
| **OrderBy** (Asc) | Küçükten büyüğe sıralar | `OrderBy(x => x.Price)` |
| **OrderByDescending** (Desc) | Büyükten küçüğe sıralar | `OrderByDescending(x => x.Price)` |
| **Reverse** 🟡 | Sırayı ters çevirir | `list.Reverse()` |
| **Take** | İlk N kaydı alır | `Take(5)` |
| **Skip** | İlk N kaydı atlar | `Skip(10)` |
| **TakeLast** 🟡 | Son N kaydı alır | `list.TakeLast(3)` |
| **SkipLast** 🟡 | Son N kaydı atlar | `list.SkipLast(2)` |
| **Chunk** 🟡 | Listeyi N'li parçalara böler | `list.Chunk(4)` |

```csharp
// Sayfalama: 3. sayfa, sayfa başı 10 ürün
context.Products.OrderBy(x => x.Id).Skip(20).Take(10).ToList();
```

## 7) Gruplama ve Birleştirme (Join)

| Metot | Ne işe yarar? | Örnek |
|---|---|---|
| **GroupBy** | Bir alana göre gruplar | `GroupBy(x => x.CategoryId)` |
| **Join** | İki tabloyu ortak alanla birleştirir (INNER JOIN) | `products.Join(categories, p => p.CategoryId, c => c.Id, (p, c) => new { p.Name, c.CategoryName })` |
| **GroupJoin** | Birleştirir + gruplar (LEFT JOIN benzeri) | `categories.GroupJoin(products, c => c.Id, p => p.CategoryId, (c, ps) => new { c.CategoryName, Count = ps.Count() })` |
| **from** | Sorgu yazım şekli (query syntax), SQL'e benzer | `from p in context.Products where p.Stock > 0 select p` |

## 8) Küme (Set) İşlemleri — İki Listeyi Karşılaştırma

| Metot | Ne işe yarar? |
|---|---|
| **Concat** | İki listeyi uç uca ekler (tekrarlar kalır) |
| **Union** | İki listeyi birleştirir, tekrarları kaldırır |
| **UnionBy** | Union, ama belirli bir alana göre tekrar kontrolü |
| **Intersect** | İki listede **ortak** olanlar |
| **Except** | 1. listede olup 2. listede **olmayanlar** |
| **ExceptBy** | Except, ama belirli bir alana göre |

```csharp
var a = new[] { 1, 2, 3 };  var b = new[] { 3, 4 };
a.Union(b);     // 1,2,3,4
a.Intersect(b); // 3
a.Except(b);    // 1,2
```

## 9) Liste Başına/Sonuna Ekleme 🟡

| Metot | Örnek |
|---|---|
| **Append** | Sonuna ekler → `list.Append(99)` |
| **Prepend** | Başına ekler → `list.Prepend(0)` |
| **DefaultIfEmpty** | Liste boşsa varsayılan bir değer döner → `list.DefaultIfEmpty(0)` |

## 10) Performans ve Dönüştürme

| Metot | Ne işe yarar? |
|---|---|
| **AsNoTracking** 🟢 | Sadece okuma yapılacaksa takibi kapatır → **daha hızlı** (listeleme sayfaları için ideal) |
| **AsQueryable** | Listeyi sorgulanabilir yapar; filtreleri adım adım eklemeye yarar |
| **AsParallel** 🟡 | Bellekteki büyük listeyi çok çekirdekte paralel işler (PLINQ) |
| **Cast** 🟡 | Elemanları başka tipe çevirir → `list.Cast<Product>()` |
| **Index** 🟡 (.NET 9) | Her elemanı sıra numarasıyla verir → `foreach (var (i, p) in list.Index())` |

```csharp
var list = context.Products.AsNoTracking().ToList(); // sadece listeleme
```

---

### 💡 Akılda Kalması Gerekenler
- `Add / Update / Remove` → **SaveChanges()** çağrılmadan veritabanına yazılmaz.
- `Find` sadece **Id** ile arar; diğer alanlar için `FirstOrDefault` kullan.
- `ToList()` sorguyu **çalıştırır**; ondan önce yazılan `Where/OrderBy/Take` SQL'e çevrilir, sonra yazılanlar bellekte çalışır.
- Sadece listeleme yapan sayfalarda `AsNoTracking()` kullan.
- 🟡 işaretli metotları genelde `ToList()`'ten **sonra** kullan.

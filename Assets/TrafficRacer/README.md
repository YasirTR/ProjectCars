# Cars Trainer — TrafficRacer prototipi

`Assets/Scenes/TrafficRacer.unity` sahnesini açıp Play düğmesine basın. Bağımsız uygulama için sahneyi Build Profile sahne listesine ekleyin.

## Kontroller

| Giriş | İşlev |
| --- | --- |
| W / Yukarı veya GAZ | Gaz |
| S / Aşağı veya FREN | Fren |
| A–D / Sol–Sağ veya SOL/SAĞ | Ön tekerlekleri yönlendirme |
| R veya Yeniden Başlat | Kaza sonrasında yeni sürüş |

Araç durarak başlar. Hareketi mevcut `Assets/Scripts/CarMovement.cs`, dinamik Rigidbody ve dört WheelCollider üretir. Eski bağımsız `ArcadePlayerController` kaldırılmıştır. Direksiyon aracın gerçek yönünü değiştirir; yüksek hızlarda direksiyon açısı azaltılır. Devrilmeyi önlemek için Rigidbody X/Z dönüşleri kilitlidir. Trafiğe veya yol kenarı bariyerine çarpınca sürüş biter.

Dokunmatik butonlar basılı tutularak kullanılır. Gaz ve yönlendirme aynı anda çalışır; fren gaza önceliklidir. Parmak kaldırma, iptal, butondan çıkma, odak kaybı, kaza ve yeniden başlatma girdileri temizler. Butonlar fareyle de kullanılabilir. Mobilde klavye yardım metni gizlenir; HUD ekranın güvenli alanını izler.

## Araç ve istatistikler

`TrafficPlayer` üzerindeki `CarMovement.miniGameControls` dışarıdan gaz/fren/direksiyon girdisi alır ve her fizik adımında aynı araçtaki `Stats` değerlerini okur:

| Stats alanı | Sürüş etkisi | Başlangıç değeri |
| --- | --- | --- |
| torque | Arka tekerlek motor torku | 1800 |
| maxSpeed | Azami hız, km/h; sınırda motor torku kesilir | 180 |
| grip | Azami direksiyon açısı; 0–45 dereceyle sınırlanır | 25 |

Bu değerleri değiştiren geliştirmeler sürüşe anında yansır. Fren torku `CarMovement.brakeTorque` alanından gelir. Mevcut koddaki gibi `grip` direksiyon açısıdır; lastik sürtünme katsayısı değildir. Sağlık/turbo için yeni bir mini oyun mekaniği eklenmemiştir. `Stats.setStats()` hâlâ boştur: parça seçiminden istatistik hesaplama ve garajdaki seçili aracı mini oyuna taşıma ayrı işlerdir.

`miniGameControls` varsayılan olarak kapalıdır; mevcut sahnelerin eski kontrol yolu korunur. Önceki dosya adı `CarsMovement.cs`, sınıf adıyla eşleşmesi için `CarMovement.cs` yapılmıştır; meta GUID korunmuştur. Ortak scriptler `CarsTrainer.Vehicles` assembly'sindedir.

## Mini oyun bileşenleri

- `TrafficPlayerVehicle`: Klavye/dokunma girdilerini CarMovement'e iletir; kaza, durdurma ve yeniden başlatmayı yönetir. Normal sürüşte konum veya hız uygulamaz.
- `TrafficRacerGame`: Mesafe, oyun durumu ve 2 km civarında dünya koordinatlarının küçültülmesi.
- `EndlessRoad`: Fizik collider'ları olan on adet 60 metrelik yol parçasını yeniden kullanır.
- `TrafficSpawner` / `TrafficVehicle`: 24 araçlık havuz, ortak trafik hızı ve en fazla iki dolu şeritli gruplar. Minimum sıra aralığı azami bağıl hız, dört saniyelik manevra payı ve tepki süresiyle hesaplanır; bu her direksiyon ayarı için geçiş garantisi değildir.
- `TrafficFollowCamera`: Yumuşatılmış takip kamerası.
- `TrafficRacerHud`, `TouchDrivingControls`, `TouchHoldButton`, `TrafficSafeArea`: Hız/mesafe, yeniden başlatma ve mobil kontroller.
- `Editor/TrafficRacerSceneBuilder`: Sahne/prefab oluşturma ve mevcut prototipi CarMovement'e dönüştürme aracı.

Yeniden başlatma fizik hızını, dönüşü, interpolasyon geçmişini, yol parçalarını, trafik havuzunu, mesafeyi ve kamerayı sıfırlar. Sahne yeniden yüklenmez.

## Doğrulama

23 Ekim 2026, Unity 6000.0.82f1: script derlemesi ve üç PlayMode testi geçti. Testler fiziksel tekerlek sürüşü, klavye gaz/direksiyon/fren, çalışma anında Stats değişiklikleri, trafik çarpışması, 1200 metreden yeniden başlatma ve dokunmatik buton girdilerinin CarMovement'e iletilmesini kapsar. Dokunmatik test pointer olaylarını doğrudan çağırır; fiziksel cihaz testi değildir. Android/iOS cihaz ve bağımsız build testi yapılmadı.

Test Runner → PlayMode → `CarsTrainer.TrafficRacer.Tests` üzerinden çalıştırılabilir. SampleScene, TrafficMiniGame ve Input Action varlıkları değiştirilmedi.

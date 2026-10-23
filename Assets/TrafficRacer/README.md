# Cars Trainer — TrafficRacer prototipi

`Assets/Scenes/TrafficRacer.unity` sahnesini açıp **Play** düğmesine basın. Manuel referans atamak veya sahneyi Build Settings'e eklemek gerekmez. Bağımsız bir uygulama derleyecekseniz bu sahneyi ilgili Build Profile'ın sahne listesine ekleyin.

## Kontroller

| Giriş | İşlev |
| --- | --- |
| W / Yukarı | Gaz |
| S / Aşağı | Fren; araç sıfıra kadar yavaşlar, geri gitmez |
| A–D / Sol–Sağ | Serbest, yumuşatılmış yanal direksiyon |
| R veya Yeniden Başlat | Kaza sonrasında yeni sürüş |
| SOL / SAĞ ekran butonları | Basılı tutulduğu sürece yönlendirme |
| GAZ / FREN ekran butonları | Basılı tutulduğu sürece gaz / fren |

Araç 108 km/h ile başlar; gaz bırakıldığında hafifçe yavaşlar. Hız sınırı 180 km/h. Input System'in `Keyboard` API'si kullanılır; ana oyunun Input Action varlıklarına müdahale edilmez.

Dokunmatik butonlar ekranın altındadır: solda SOL/SAĞ, sağda FREN/GAZ. Gaz ve yönlendirme farklı parmaklarla aynı anda kullanılabilir. Gaz ve frene birlikte basılırsa fren önceliklidir; sağ ve sola birlikte basılırsa yön girdileri birbirini götürür. Parmak kaldırıldığında, dokunma iptal edildiğinde veya butondan dışarı kaydırıldığında o parmağın girdisi bırakılır. Aynı butondaki ikinci parmak bağımsız izlenir. Kaza, yeniden başlatma, butonların gizlenmesi ve uygulamanın odağını kaybetmesi/arka plana geçmesi tutulan girdileri temizler. Basılı butonun rengi açılır.

Butonlar masaüstünde fareyle de kullanılabilir; klavye çalışmaya devam eder. Mobilde klavye yardım metni gizlenir. HUD, `Screen.safeArea` içinde yer alır ve ekran boyutu/yönü değişince yeniden yerleşir. Mevcut EventSystem ve InputSystemUIInputModule çoklu dokunmayı işler; ek paket gerekmez.

## Tasarım ve dosyalar

Mevcut `CarsMovement.cs` içindeki `CarMovement`, dört WheelCollider ve `Stats` üzerinden tork/direksiyon kullanıyor. SampleScene'de araç sahne nesnesi olarak bulunuyor; ayrı bir mevcut araç prefabı yok. Ana kameranın fiziksel sürüşe bağlı sahne düzeni mini oyun için tekrar kullanılmadı.

Mini oyun, `CarsTrainer.TrafficRacer` namespace'i ve ayrı assembly altında tamamen bağımsızdır:

- `ArcadePlayerController`: FixedUpdate'te kinematik Rigidbody hareketi; gaz, fren, yumuşatılmış yanal hız, yol sınırı ve sadece görsel gövde dönüşü. Araç devrilmez. Trafik trigger'ları ve ek BoxCast taraması çarpışmayı algılar.
- `TrafficVehicle`: Küp trafik aracının düz ilerlemesi ve havuzdan etkinleştirilmesi.
- `TrafficSpawner`: Önceden oluşturulan 24 araçlık havuz; önde üretim, geride ve çok uzakta geri toplama. Yoğunluğa göre bir veya iki farklı şeritte araç grupları oluşturur.
- `EndlessRoad`: On adet 60 metrelik yol parçasını yeniden kullanır.
- `TrafficFollowCamera`: Yanal hareketi kısmen izleyen, SmoothDamp kullanan üçüncü şahıs kamera.
- `TrafficRacerGame`: Başlatma, çarpışma, mesafe, yeniden başlatma ve uzun sürüşte koordinatları küçültme. Global `Time.timeScale` değerini değiştirmez.
- `TrafficRacerHud`: TMP hız/mesafe göstergeleri ve çalışan yeniden başlatma butonu. Bir Canvas, bir EventSystem ve InputSystemUIInputModule vardır. Türkçe karakterler mini oyuna ait statik font atlasındadır.
- `TouchHoldButton` / `TouchDrivingControls`: Parmak kimliklerini bağımsız izleyen basılı tutma butonları ve gaz/fren/direksiyon girdileri.
- `TrafficSafeArea`: HUD'u çentik ve sistem gezinme alanlarının dışında tutar.
- `Editor/TrafficRacerSceneBuilder`: Sahneyi ve mini oyuna ait prefab/materyalleri Unity API'leriyle oluşturan araç. Var olan TrafficRacer sahnesinin üzerine yazmaz.
- `Tests/TrafficRacerPlayModeTests`: Klavye, sınırlar, gerçek collider çarpışması, buton/R ile yeniden başlatma, yüksek hızda çarpışma ve 5,1 km trafik/yol testleri.

## Inspector ayarları

`ArcadePlayer`: başlangıç/azami hız, gaz/fren ivmesi, gaz bırakma yavaşlaması, yanal hız ve ivme, görsel dönüş. Hız değerleri **m/s**, HUD değeri **km/h** cinsindedir.

`TrafficPool`: `density`, `trafficSpeed`, `spawnAhead`, `despawnBehind`, `rowSpacing`, `poolSize`, `reactionTime` ve renkler. Trafik hızı yeni sürüş başlarken alınır. Tüm trafik ortak hızda gider; bu bilinçli tercih, yavaş aracı yakalama ve grupların birleşmesi sorunlarını önler. Yoğunluk artırılsa bile güvenli sıra aralığı korunur. Bir grupta en fazla iki şerit doludur. Gruplar arasındaki minimum boşluk oyuncunun azami bağıl hızı, üç şeridi geçme süresi, yanal ivme ve tepki süresinden hesaplanır. Böylece dört şeritlik araç duvarları oluşmaz. Araçlar şerit değiştirmez.

`Main Camera`: takip mesafesi/yüksekliği, yanal takip oranı ve yumuşatma süresi.

Sürüş sırasında her 2 km civarında dünya koordinatları küçültülür; toplam mesafe korunur. Yol ve araç sayısı sürüş süresiyle büyümez. Yeniden başlatma sahneyi yeniden yüklemez, havuzu ve mesafeyi sıfırlar.

## Doğrulama

Unity 6000.0.82f1 üzerinde 22 Ekim 2026 tarihinde yedi davranış testi tek çalıştırmada geçti: klavye/sınırlar, çarpışma/yeniden başlatma, uzun mesafeden art arda yeniden başlatma, duran oyuncu/yüksek hız çarpışması, 5,1 km havuz/yol/koordinat, eşzamanlı dokunmatik gaz/direksiyon/fren ve dokunmayı bırakma/iptal/odak kaybı testleri. Dokunma testleri sanal bir Input System Touchscreen cihazından gerçek UI raycast ve pointer olayları üretir. Normal kamera ve HUD açıkken dokunmatik butonların yerleşimi ayrıca görüntüyle kontrol edildi. Script derlemesinde hata bulunmadı. Fiziksel Android/iOS cihaz testi ve bağımsız uygulama build'i yapılmadı.

Yeniden başlatmada Rigidbody interpolasyon geçmişi temizlenir; fizik ve görsel araç konumu aynı karede sıfırlanır. Kamera bu eşitlemeden sonra başlangıca alınır. Yol parçalarının geri dönüşümü görsel konum yerine fizik konumunu kullanır. Uzun mesafeden yeniden başlatma testi, 1200/1900/2200/1400 metrede buton ve R ile tekrarları ve dünya koordinatı kaydırıldıktan sonraki yeniden başlatmayı kapsar.

Unity Test Runner → PlayMode → `CarsTrainer.TrafficRacer.Tests` üzerinden testleri çalıştırabilirsiniz. Davranış testleri yazılımsal çizimin yavaş olduğu ortamlarda da ilerlemek için yalnızca test oturumu boyunca kamera ve Canvas çizimini kapatır; dokunma testleri UI raycast için Canvas'ı tekrar açar. Gerçek fizik, Input System ve UI buton olayları çalışmaya devam eder. Uzun sürüş testi trafik çarpışmalarını kapatır; çarpışma davranışı ayrı testlerde doğrulanır.

Ana oyunun scriptleri, SampleScene, mevcut TrafficMiniGame sahnesi, Input Action varlıkları ve paket sürümleri değiştirilmemiştir.

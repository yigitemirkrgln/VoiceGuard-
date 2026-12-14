# VoiceGuard-
Ses kayıtlarını sentetik (yapay üretilmiş / klonlanmış) ses analizine hazırlayan Windows masaüstü uygulaması.
VoiceGuard, bir ses dosyasını veya mikrofonla alınan kısa bir kaydı analiz sürecine sokmadan önce doğrular, uygun biçime getirir ve tutarlı bir kullanıcı akışı içinde sunar. Proje; C# ve .NET 8 üzerinde Windows Forms ile geliştirilmiştir.
Önemli: Analiz modeli henüz sisteme bağlanmamıştır. Uygulamanın ürettiği çıktılar kesin doğrulama veya kanıt niteliği taşımaz. Arayüz, ileride eklenecek bir tespit modelinin yerleştirileceği altyapıyı ve kullanıcı deneyimini kurmayı amaçlar.
Özellikler
Dosya yükleme
Sürükle-bırak ve dosya seçme ile yükleme
WAV, MP3, FLAC, OGG ve M4A biçim desteği
50 MB boyut sınırı
Uzantı denetimi ile dosya imzası doğrulamasının birlikte uygulanması: uzantısı değiştirilmiş veya içeriğiyle uyuşmayan dosyalar kod çözücüye ulaşmadan reddedilir
Mikrofonla kayıt
NAudio tabanlı kayıt
16 kHz mono veya 44,1 kHz stereo seçenekleri
Kayıt sırasında canlı seviye çubuğu
Maksimum süre sınırı
Kısa kayıt uyarısı
Ayarlar
Mikrofon seçimi ve test kaydı
Tespit hassasiyeti eşiği
Gizlilik seçenekleri
Ayarların JSON dosyasında saklanması
Arayüz
Beş farklı tema
Farklı ışık koşullarında okunabilirlik için tema seçeneği 

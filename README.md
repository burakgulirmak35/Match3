# Match-3 Puzzle Game — Core Gameplay Implementation

Unity 6000.3.11f1 ile geliştirilmiş, grid tabanlı bir match-3 puzzle oyununun core gameplay katmanı.

---

## 🎥 Gameplay Video

[![Gameplay Video](https://img.youtube.com/vi/mfxmsKtx2y0/0.jpg)](https://youtu.be/mfxmsKtx2y0)

---

## 📱 Build

Projeye ait Android build dosyası repo içerisinde paylaşılmıştır.

Core gameplay akışı, input sistemi ve performans davranışı gerçek cihaz üzerinde test edilebilir.

---

## 🎯 Amaç

Bu çalışma:

- doğru  
- stabil  
- performanslı  
- modüler  

bir core gameplay sistemi oluşturmayı hedefler.

Odak tamamen gameplay logic ve sistem tasarımıdır.

---

## 🧠 Mimari

### Event-Driven Architecture

Sistemler arası bağımlılığı azaltmak için GameEvents kullanılmıştır.

Input → SwapRequested  
Board → işlemi yapar  
Board → State değiştirir  
FX / Audio → dinler  

- Input sadece event üretir  
- Board gameplay’i yönetir  
- Diğer sistemler sadece dinler  

---

### State Machine

Idle → Swapping → Resolving → Idle  

- Input sadece Idle state’te aktif  
- Resolve sırasında input kilitlenir  

---

### Object Pooling

- CandyPool  
- ParticlePool  
- MatchResult pooling  

Instantiate / Destroy minimize edildi  
GC spike azaltıldı  

---

## 🎮 Core Gameplay

### Gameplay Flow

1) Swap  
2) Match kontrolü  
3) Clear  
4) Drop  
5) Fill  
6) Cascade  

- Illegal move geri alınır  
- Cascade otomatik çalışır  
- Chain reaction desteklenir  

---

### Resolve Pipeline

Swap → Match → Clear → Drop → Fill → Match → ...

---

### Special Tile (Line Blast)

- 4+ eşleşmede oluşur  
- Satır + sütun temizler  
- Chain reaction desteklenir  

---

### Board Garantileri

- Başlangıçta match yok  
- En az 1 valid move var  

while (HasMatch || !HasMove)  
    Shuffle  

---

## 💡 Hint Sistemi

- 5 saniye input yoksa çalışır  
- İlk valid move gösterilir  
- Input gelince resetlenir  

---

## 🧩 Grid & Data

LevelData  
- Grid boyutu (NxM)  
- Tile set  

GameSettings  
- Timing değerleri  
- Layout ayarları  

Data-driven yapı kullanılmıştır  

---

### Game Settings

![GameSettings](Images/game_settings.png)

---

### Level Data

![LevelData](Images/level_data.png)

---

## 🎯 Input Handling

Case kapsamında Unity’nin yeni Input System’i kullanılmıştır.

Bu nedenle klasik `OnMouse` eventleri yerine fizik tabanlı raycast tercih edilmiştir.

Sebep:
- Yeni Input System ile uyumlu çalışır  
- Mouse ve touch input tek bir sistem üzerinden yönetilebilir  
- World-space objelerle doğrudan ve kontrol edilebilir etkileşim sağlar  
- UI bağımlılığını ortadan kaldırır  

---

## 🎥 Kamera & Layout

- Grid’e göre otomatik scale  
- Aspect ratio uyumlu  

---

## 🧩 Sprite Atlas Kullanımı

Projede sprite atlas kullanılmıştır.

Amaç:
- Draw call sayısını azaltmak  
- Render performansını artırmak  
- Mobil cihazlarda daha stabil FPS sağlamak  

---

## 🎨 Visual & Audio Notu

Case gereği audio, VFX ve animasyon sistemleri minimum seviyede tutulmuştur.

- Event-driven basit SFX sistemi kullanılmıştır  
- Particle efektleri temel geri bildirim amacıyla eklenmiştir  
- Animasyonlar (drop, swap vb.) core gameplay odaklı, basit ve deterministik tutulmuştur  
- Gelişmiş görsel ve işitsel polish bilinçli olarak yapılmamıştır  

---

## ⚙️ Teknik Kararlar

Immutable Move Check  
- Grid değiştirilmeden valid move kontrol edilir  

Single Clear Pipeline  
- Tüm clear işlemleri tek listede yapılır  
- Tek animasyon  
- Tek cleanup  

---

## 🧪 Trade-off

Bu projede:

- Deterministic gameplay  
- Low allocation  
- Low coupling  

önceliklendirilmiş, görsel polish ikinci planda bırakılmıştır.

---

## ⚠️ Bilinen Eksikler

- UI minimal  
- Score sistemi yok  
- Meta / progression yok  
- Gelişmiş VFX ve audio yok  
- Farklı special kombinasyonları yok (bomb, color bomb vb.)  

### Neden?

Bu eksikler bilinçli olarak bırakılmıştır.

Case kapsamında:
- Odak core gameplay sistemleridir  
- UI, meta sistemler ve görsel polish kapsam dışıdır  

Bu nedenle:
- Gameplay doğruluğu  
- Sistem mimarisi  
- Performans ve stabilite  

önceliklendirilmiş, diğer sistemler minimal tutulmuştur.

---

## 🚀 Geliştirme Alanları

- Bomb / L-T match  
- Color bomb  
- Score sistemi  
- UI / polish  

---

## 📝 Not

Projede kullanılan background ve icon görselleri **nanobanana2** ile üretilmiştir.

---

## 📌 Sonuç

Bu projede:

- Deterministic gameplay akışı  
- Stabil ve öngörülebilir resolve sistemi  
- Düşük allocation hedefi  
- Event-driven mimari  

odak alınarak core gameplay sistemi geliştirilmiştir.

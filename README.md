# 🚀 C# Practice Projects / Pratik Projeleri

🌍 *Choose your language / Dil seçiminizi yapın:*
- [🇬🇧 English Version](#english-version)
- [🇹🇷 Türkçe Sürüm](#türkçe-sürüm)

---

## English Version

This repository contains my terminal-based practice applications, algorithm solutions, and university projects developed with C#.

### 🪐 Project 1: Space Mission Simulator

A terminal-based resource management and strategy game written in C# for Dokuz Eylül University Computer Engineering coursework.

#### 📌 Key Features
- **Resource Management:** Balance your Credits, Fuel, Oxygen, Energy, and Spaceship Health across turn-based days.
- **Exploration & Mining:** Travel to Mercury, Mars, and Europa. New planets require completing specific prerequisites on previous ones (e.g., collecting 4 minerals from Mercury to unlock Europa).
- **Supply Station:** Trade collected minerals for credits, repair your spaceship, and replenish life-support resources (oxygen, fuel, energy).
- **Technical Constraints:** Developed purely with base programming structures (`if-else`, `switch-case`, `while`) without using `Array` or `List` collections.

#### 📸 Screenshots

Main Menu & Mission Status:

![Main Menu](images/spc%20menu.png)

Supply Station Interface:

![Supply Station](images/spc%20supply.png)

---

### 🧩 Project 2: Shape Shifter

A terminal puzzle game where the objective is to match a randomly generated 3x3 "Game Board" to a "Target Board" by shifting symbols along the x and y axes.

#### 📌 Key Features
- **Dynamic Board:** Players set the number of symbol types (NOTOS, 1-5), number of symbols (NOS, 1-6), and maximum allowed shifts at the start of the game.
- **Two Game Modes:** Play manually in Human mode (0) or let the AI search for the best shift combinations in Computer mode (1).
- **Scoring System:** Dynamic end-game score calculated based on the difficulty weight of the matched boxes and the remaining shift count.
- **Technical Details:** Built without using 2D Arrays. Uses 9 independent variables (`box1` to `box9`) and custom algorithms for row/column shifting logic.

#### 📸 Screenshots

Initial Game Board:

![Game Board](images/ss%20menu.png)

Successful match in Human Mode:

![Human Mode Match](images/ss%20human.png)

AI shift attempt in Computer Mode:

![Computer Mode](images/ss%20computer.png)

---
---

### 🚆 Project 3: Fleet Plan Management System

A terminal-based train and wagon management application written in C#. It tracks materials and their weights across a fleet using two-dimensional arrays.

#### 📌 Key Features
- **Fleet Management:** Add, remove, copy and move trains or wagons.
- **Material Handling:** Load and unload wagons, combine or split materials, and view their weights.
- **File Operations:** Load a plan from `fleetPlan.txt` and save changes back to the file.
- **Console Interface:** Enter commands such as `seeDetails(C1)` to inspect a wagon.

#### 📸 Screenshots

Fleet overview after loading a local sample plan:

![Fleet overview](images/fleet-plan-overview.png)

Material details after running `seeDetails(C1)`:

![Wagon details](images/fleet-plan-details.png)

---

## Türkçe Sürüm

Bu depo, C# ile geliştirilmiş terminal tabanlı pratik uygulamalarını, algoritma çözümlerini ve üniversite projelerini içermektedir.

### 🪐 Proje 1: Space Mission Simulator

Dokuz Eylül Üniversitesi Bilgisayar Mühendisliği dersi için C# diliyle yazılmış, terminal tabanlı bir kaynak yönetimi ve strateji oyunudur.

#### 📌 Temel Özellikler
- **Kaynak Yönetimi:** Kredi, Yakıt, Oksijen, Enerji ve Uzay Gemisi Sağlığı değerlerini gün bazlı turlarla dengede tutmanız gerekir.
- **Keşif ve Madencilik:** Merkür, Mars ve Europa gezegenlerine seyahat edilebilir. Yeni gezegenlerin kilidini açmak için önceki gezegenlerde belirli görevleri (örneğin Merkür'den 4 maden toplamak) tamamlamanız gerekir.
- **Tedarik İstasyonu (Supply Station):** Toplanan madenleri krediye çevirebilir, uzay gemisini tamir edebilir ve can destek kaynakları (oksijen, yakıt, enerji) satın alabilirsiniz.
- **Teknik Kısıtlamalar:** Proje kodlamasında `Array` veya `List` gibi veri yapıları kullanılmamış; oyun motoru tamamen temel programlama yapıları (`if-else`, `switch-case`, `while`) üzerine inşa edilmiştir.

#### 📸 Ekran Görüntüleri

Oyunun ana menüsü ve anlık görev durumu:

![Ana Menü](images/spc%20menu.png)

Tedarik İstasyonu (Market) arayüzü:

![Market Arayüzü](images/spc%20supply.png)

---

### 🧩 Proje 2: Shape Shifter

Rastgele oluşturulan 3x3'lük bir başlangıç tahtasındaki (Game Board) sembolleri x ve y eksenlerinde kaydırma (shift) işlemleri uygulayarak "Hedef Tahta" (Target Board) düzenine benzetmeye çalıştığınız bir terminal bulmaca oyunudur.

#### 📌 Temel Özellikler
- **Dinamik Oyun Alanı:** Oyun başında sembol türü sayısı (NOTOS, 1-5 arası), yerleştirilecek sembol sayısı (NOS, 1-6 arası) ve maksimum hamle sayısı (Shift) oyuncu tarafından belirlenir.
- **İki Farklı Oyun Modu:** Oyunu İnsan (Human - 0) modunda kendiniz çözebilir veya Bilgisayar (Computer - 1) modunda yapay zekanın en iyi hamle kombinasyonunu bulmaya çalışmasını izleyebilirsiniz.
- **Skor Sistemi:** Hedef tahtayla eşleşen kutuların zorluk değerlerine ve oyunu bitirdiğinizde elinizde kalan hamle sayısına göre oyun sonunda dinamik bir puan hesaplanır.
- **Teknik Detaylar:** Matris (2D Array) belleği kullanılmadan, 9 farklı kutu `box1`'den `box9`'a kadar bağımsız değişkenlerde tutularak satır/sütun kaydırmaları özel algoritmalarla işlenmiştir.

#### 📸 Ekran Görüntüleri

Oyunun başlangıç durumu ve tahta yapısı:

![Oyun Tahtası](images/ss%20menu.png)

İnsan modunda hedefin başarıyla eşleştirilmesi ve oyun sonu puan tablosu:

![Oyun Sonu](images/ss%20human.png)

Bilgisayar (AI) modunda yapay zekanın hamle denemesi:

![Bilgisayar Modu](images/ss%20computer.png)

---
---

### 🚆 Proje 3: Fleet Plan Management System

C# ile geliştirilmiş, tren ve vagon planlarını yöneten terminal uygulamasıdır. Malzemeleri ve ağırlıklarını iki boyutlu dizilerde tutar.

#### 📌 Temel Özellikler
- **Filo Yönetimi:** Tren ve vagon ekleme, silme, kopyalama ve taşıma.
- **Malzeme İşlemleri:** Vagonlara yükleme ve boşaltma, malzemeleri birleştirme ve ayırma, ağırlıkları görüntüleme.
- **Dosya İşlemleri:** `fleetPlan.txt` dosyasından plan yükleme ve değişiklikleri dosyaya kaydetme.
- **Konsol Arayüzü:** `seeDetails(C1)` gibi komutlarla vagon bilgilerini görüntüleme.

#### 📸 Ekran Görüntüleri

Yerel örnek plan yüklendikten sonra filo görünümü:

![Filo görünümü](images/fleet-plan-overview.png)

`seeDetails(C1)` komutundan sonra malzeme ayrıntıları:

![Vagon ayrıntıları](images/fleet-plan-details.png)

---

## 💻 How to Run / Nasıl Çalıştırılır?

To compile and run any of the projects locally, navigate to the project directory in your terminal and use the standard .NET CLI commands:

Projelerden herhangi birini yerel ortamınızda derleyip çalıştırmak için terminalinizde projenin bulunduğu dizine gidin ve standart .NET CLI komutlarını kullanın:

```bash
dotnet build
dotnet run
```

For Fleet Plan Management System, run the commands from `FleetPlanManagementSystem`. The application creates an empty `fleetPlan.txt` if one is not available. Enter `Y` to load an existing plan and `exit()` to save and quit. The screenshots use a local sample plan.

Fleet Plan Management System için komutları `FleetPlanManagementSystem` klasöründe çalıştırın. Dosya yoksa uygulama boş bir `fleetPlan.txt` oluşturur. Mevcut planı yüklemek için `Y`, kaydedip çıkmak için `exit()` yazın. Görüntüler yerel bir örnek planla alınmıştır.


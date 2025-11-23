# Simple ToDo App
Bu proje, C# kullanılarak geliştirilmiş basit ve kullanıcı dostu bir konsol tabanlı görev yönetim uygulamasıdır. Görev ekleme, listeleme, tamamlama ve silme işlemlerini destekler. Uygulama OOP prensiplerine göre tasarlanmış olup renkli terminal çıktısıyla daha anlaşılır bir arayüz sunar.

## 🚀 Özellikler
- Görev ekleme  
- Görevleri listeleme  
- Görev tamamlama  
- Görev silme  
- Otomatik görev numaralandırma (ID sistemi)  
- Renkli konsol çıktısı  
- Null-safe giriş alma  
- Temiz OOP mimarisi (TaskItem + TaskManager)

## 🏛️ Mimari Yapı
### 1. TaskItem
Her görevin temel bilgilerini içerir:
- Id  
- Title  
- IsDone  

### 2. TaskManager
Görevleri yönetmekten sorumludur:
- AddTask()
- ListTasks()
- CompleteTask()
- DeleteTask()

### 3. Program
Kullanıcı ile etkileşimi sağlar ve menüyü yönetir.

## 📋 Kullanım
Uygulama çalıştırıldığında kullanıcıya bir menü sunulur:
=== Simple Todo App ===
1.Gorev ekle
2.Gorevleri listele
3.Gorevi tamamla
4.Gorev sil
5.Cikis

Kullanıcı istediği seçeneği girerek görev yönetimini gerçekleştirebilir.

## 🛠️ Teknolojiler
- C# (.NET 8)
- Console Application
- OOP (Object-Oriented Programming)

## 👤 Geliştirici
**Fatmagül ÇELİK**  
Bilgisayar Mühendisliği Öğrencisi  
# Sportify

## Çalışma Ortamında Geliştirme ve Test

Bu depo üzerinde çalışırken değişiklikleri doğrudan `main` dalına göndermeden önce yerel geliştirme ortamında incelemek ve test etmek için aşağıdaki adımları izleyebilirsin:

1. **Yeni bir dal oluştur**  
   ```bash
   git checkout -b feature/yoklama-iyilestirme
   ```
   Bu sayede yaptığın değişiklikler `main` dalından izole edilir.

2. **Güncel kodu çek**  
   Uzaktaki depodaki son değişiklikleri almak için:
   ```bash
   git fetch origin
   git rebase origin/main
   ```
   veya `git pull --rebase` kullanarak dalını güncel `main` üzerine taşıyabilirsin.

3. **Çözümleri derle ve test et**  
   .NET SDK yüklü bir ortamda aşağıdaki komutu çalıştırarak tüm projeleri derle:
   ```bash
   dotnet build
   ```
   Belirli test projeleri varsa `dotnet test` ile testleri çalıştırabilirsin.

4. **Uygulamaları çalıştır**  
   API ve MVC projelerini sırayla veya paralel olarak başlat:
   ```bash
   dotnet run --project Sportify.Api
   dotnet run --project Sportify.WebMVC
   ```
   Gerekirse yapılandırma dosyalarındaki bağlantı dizelerini güncelle.

5. **Değişikliklerini gözden geçir**  
   Yerel dosya değişikliklerini görmek için:
   ```bash
   git status
   git diff
   ```

6. **Hazır olduğunda commit et**  
   ```bash
   git add .
   git commit -m "Örnek: Yoklama ekranı iyileştirmeleri"
   ```

7. **Uzak depoya gönder ve Pull Request aç**  
   ```bash
   git push -u origin feature/yoklama-iyilestirme
   ```
   Daha sonra bu dal üzerinden PR açarak kod incelemesi isteyebilirsin.

Bu adımlar sayesinde `main` dalına commit atmadan önce hem kodu gözlemleyip test etmiş olursun hem de ekip ile paylaşabileceğin temiz bir geliştirme süreci izlersin.

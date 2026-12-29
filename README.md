# aiModel

Windows üzerinde GGUF modellerini OpenAI uyumlu bir HTTP API ile çalıştıran Türkçe masaüstü uygulaması. Windows x64 paketinde NVIDIA Dory 2.0 destekli llama.cpp CPU sunucusu bulunur.

## Hızlı başlangıç

1. [Windows paketini indir](https://github.com/tapsin/aiModel/releases/latest) ve ZIP dosyasını bir klasöre çıkar. Dory.exe ve llama-server.exe aynı klasörde kalmalı.
2. Dory.exe dosyasını aç. **Model seç** ile kendi GGUF dosyanı göster. Model ağırlıkları pakete dahil değildir.
3. Bağlamı, IP adresini ve portu seç. **Başlat** düğmesine bas. Başlıkta **Hazır** göründüğünde anahtarı **Kopyala** ile al.
4. İstemcide temel adres olarak `http://127.0.0.1:8092/v1`, model adı olarak `dory2` kullan. Bu ad seçilen tüm modeller için sabit API takma adıdır.

PowerShell ile deneme için anahtarı kopyaladıktan sonra çalıştır.

```powershell
$headers = @{ Authorization = "Bearer $(Get-Clipboard)" }
Invoke-RestMethod http://127.0.0.1:8092/v1/models -Headers $headers
```

## Ayarlar

- 4K ile 1M arasındaki seçimler model dosyasına göre kaydedilir. Dory 2.0 için varsayılan 128K, doğal sınır 256K'dır. 256K ve üzerinde Q8 KV önbellek ve Flash Attention açılır. Destek modele ve belleğe bağlıdır.
- Varsayılan modeli belirlemek için EXE yanına tek satırlık model.txt içine tam GGUF yolunu yaz veya AIMODEL_GGUF ortam değişkenini ayarla. Otomatik başlatma için `Dory.exe --start` kullan.
- Anahtar Windows DPAPI ile kullanıcıya bağlı olarak %LOCALAPPDATA%\DoryAPI altında saklanır. Sunucu HTTP kullanır. Yerel kullanım için 127.0.0.1 adresini koru. Anahtarını ve model.txt dosyanı paylaşma.

## Kaynaktan derleme

Windows x64, .NET Framework 4.8 ve Visual Studio C++ araçları gerekir. x64 Native Tools komut isteminde Git, CMake ve Ninja erişilebilir olmalı.

```bat
call build.cmd
git clone https://github.com/shan18/llama.cpp.git engine
git -C engine checkout c7a2009584dce855eb7dece379010e89f1ceb521
cmake -S engine -B engine-build -G Ninja -DCMAKE_BUILD_TYPE=Release -DLLAMA_BUILD_TESTS=OFF -DLLAMA_BUILD_EXAMPLES=OFF -DLLAMA_BUILD_UI=OFF -DLLAMA_SERVER_WEBUI=OFF -DLLAMA_OPENSSL=OFF -DGGML_NATIVE=OFF -DBUILD_SHARED_LIBS=OFF
cmake --build engine-build --target llama-server
copy engine-build\bin\llama-server.exe bin\
copy engine\LICENSE bin\LICENSE-llama.txt
```

Uygulama kodu [MIT](LICENSE) lisanslıdır. HatTURK logosu bu lisansın dışındadır. [llama.cpp kaynak sürümü](https://github.com/shan18/llama.cpp/tree/c7a2009584dce855eb7dece379010e89f1ceb521) kendi MIT lisansına tabidir.

---

## 💝 Destekle / Donate

Eğer bu proje sana yararlı olduysa, lütfen destekle:

### Cryptocurrency
| Blockchain | Adres |
|-----------|-------|
| **USDT (Tron/TRC20)** | `TYCK6ZyMS6UDt787foPH2QwFuvkdqMw1Jv` |

### Diğer Yöntemler
- **[NOWPayments Donation](https://nowpayments.io/donation/tapsin)** - Çeşitli kripto ve fiat seçenekleri
- **[GitHub Sponsors](https://github.com/sponsors/tapsin)** - GitHub üzerinden aylık destek
- **[Ko-fi](https://ko-fi.com/tapsin)** - Tek seferlik veya aylık bağış
- ⭐ **GitHub'da yıldız ver** - Tamamen ücretsiz ama çok yardımcı!

Tüm bağışlar projenin geliştirilmesi ve sürdürülmesine katkı sağlar. Teşekkürler! 🙏

---

Made with ❤️ by Sercan Tapşin


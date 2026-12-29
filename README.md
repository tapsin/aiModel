# aiModel

Windows üzerinde GGUF modellerini OpenAI uyumlu bir HTTP API ile çalıştıran Türkçe masaüstü uygulaması. Windows x64 üzerinde CPU, NVIDIA CUDA ve Vulkan motorlarını kullanır.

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

## GPU kullanımı

Motoru değiştirmek için **Durdur** düğmesine bas, çalışma modunu seç ve **Başlat** düğmesine bas.

| Mod | Davranış |
| --- | --- |
| Otomatik | CUDA, Vulkan ve CPU sırasıyla denenir. Başlangıçta çıkan motor için sıradaki seçenek kullanılır. |
| NVIDIA CUDA / Vulkan | Seçilen motor katman sayısını bellek durumuna göre belirler. |
| Hibrit | GPU katman sayısını elle seç. Öncelik CUDA motorundadır. |
| CPU | Tüm katmanlar işlemcide çalışır. |

GPU motorları için ilgili alt klasörde llama-server.exe ve gerekli çalışma kitaplıkları bulunmalıdır. NVIDIA göstergesi ilk ekran kartında tüm uygulamaların kullandığı toplam belleği ölçer. Üretim hızı yanıt tamamlandığında güncellenir. Dory 2.0 için 1–4 döngü seçilebilir. Düşük değerler kaliteyi etkileyebilir.

## Ayarlar

- 4K ile 1M arasındaki seçimler model dosyasına göre kaydedilir. Dory 2.0 için varsayılan 128K, doğal sınır 256K'dır. CUDA ile Dory için 64K ve üzerinde, diğer durumlarda 256K ve üzerinde Q8 KV önbellek ve Flash Attention açılır. Destek modele ve belleğe bağlıdır.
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

GPU motorları için aynı CMake komutunu ayrı yapı klasörlerinde tekrarla. Vulkan SDK ile -DGGML_VULKAN=ON, CUDA Toolkit ile -DGGML_CUDA=ON ve kartına uygun CMAKE_CUDA_ARCHITECTURES değerini kullan. RTX 3060 için değer 86. Sunucuları bin/vulkan ve bin/cuda altına kopyala. CUDA 13 için cudart64_13.dll, cublas64_13.dll ve cublasLt64_13.dll çalışma zamanında bulunmalıdır.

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




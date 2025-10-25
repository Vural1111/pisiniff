# pisniff

Basit bir WinForms tabanlı ağ paket yakalama uygulaması. SharpPcap ve PacketDotNet kullanarak seçilen ağ arayüzünden paketleri listeleyen bir arayüze sahiptir.

## Visual Studio 2022 ile geliştirme
1. Depoyu klonlayın veya kaynak kodunu indirin.
2. Visual Studio 2022'de **File > Open > Project/Solution** menüsünden `pisniff.csproj` dosyasını açın.
3. Solution Explorer'da projeye sağ tıklayıp **Manage NuGet Packages...** menüsüne girin.
4. **Browse** sekmesinden şu paketleri arayıp yükleyin:
   - `SharpPcap`
   - `PacketDotNet`
5. Gerekirse `Tools > NuGet Package Manager > Package Manager Console` üzerinden aşağıdaki komutlarla da kurabilirsiniz:
   ```powershell
   Install-Package SharpPcap
   Install-Package PacketDotNet
   ```
6. Projeyi **Debug > Start Debugging** diyerek çalıştırabilir veya **Build > Build Solution** ile derleyebilirsiniz.

## Raspberry Pi'ye yayınlama (publish) ve çalıştırma
1. Visual Studio'da projeye sağ tıklayıp **Publish** menüsünü seçin.
2. **Folder** profilini oluşturup hedefi örneğin `bin/Release/net8.0-windows/publish` olarak belirleyin.
3. **Configuration** bölümünden `Release`, `Target framework` bölümünden `.NET 8`, `Target runtime` kısmından Raspberry Pi'nin mimarisine uygun bir runtime (örneğin `linux-arm` veya `linux-arm64`) seçin.
4. **Publish** diyerek çıktıları üretin.
5. Oluşan yayın klasörünü Raspberry Pi'ye `scp` veya USB bellek ile aktarın:
   ```bash
   scp -r bin/Release/net8.0-windows/publish pi@raspberrypi.local:~/pisniff
   ```
6. Raspberry Pi'de ilgili klasöre gidip çalıştırın:
   ```bash
   cd ~/pisniff
   ./pisniff
   ```

> Not: WinForms arayüzünün çalışabilmesi için Raspberry Pi'de bir grafik ortamı bulunmalıdır.

## Root yetkileri hakkında
Paket yakalama işlemi için ağ arayüzlerine ham erişim gereklidir. Raspberry Pi (Linux) üzerinde uygulamayı yetkili kullanmak için aşağıdaki komutla gerekli yetkileri verebilirsiniz:
```bash
sudo setcap cap_net_raw,cap_net_admin+eip ./pisniff
```
Yetki vermek yerine uygulamayı `sudo` ile de çalıştırabilirsiniz.

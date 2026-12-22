# Unity bağlantısı ve gerçek testler

İlk kurulum bölümünü kullanıcı bir kez uygular. Otomatik görevler yalnızca Doğrulama bölümünü kullanır.

## İlk kurulum

1. Antigravity App içinde Customizations > Plugins > Unity > Add adımını uygula. Bu eklenti Unity işlerine ilişkin yönergeler sağlar. Unity Package Manager içinde aranmaz. Antigravity CLI kuruluysa "agy plugin list" komutuyla etkinliğini kontrol et. Uygulamada / yazınca Unity komutlarını da görebilirsin.
2. Windows PowerShell'de "unity --version" ve "unity --help" çalıştır. Komut tanınmıyorsa [Unity CLI kurulum sayfası](https://docs.unity.com/en-us/unity-cli/use-unity-cli) içindeki Windows (PowerShell) sekmesinden kur. PowerShell'i yeniden aç. Unity CLI, Unity Hub ve Antigravity CLI ayrı araçlardır.
3. Açık editörü uzaktan yönetmek istersen Unity 6 veya üzeri bir projede önce temiz bir Git kaydı ya da yedek al. Projeyi Unity'de aç. PowerShell'i proje kökünde çalıştır. Başka projelere ait açık editörleri ayırt et. Aşağıdaki kurulum komutu proje paketlerini değiştirebilir. Bir kez ve doğru projede uygula.

~~~powershell
unity auth login
unity pipeline editors
~~~

Doğru projede Pipeline zaten kuruluysa kurulum adımını atla. Kurulu değilse şunu çalıştır.

~~~powershell
unity pipeline install
~~~

Unity'ye dön, paketlerin yüklenmesini ve derlemenin tamamlanmasını bekle. "unity pipeline editors" çıktısında proje yolunu ve Pipeline: Installed durumunu kontrol et.

## Doğrulama

1. Testin tek sahibi, kökte şu komutlarla aktif editörü ve kullanılabilir işlemleri kontrol eder. Doğru proje yolu kesinleşmeden editöre komut gönderme. Birden çok editör varsa yerel yardımda gösterilen --project-path seçimini kullan.

~~~powershell
unity pipeline editors --json
unity command
~~~

2. Editor yanıt veriyorsa kurulu sürümün desteklediği işlemlerle ilerle. İlk derleme başarısızsa testi geçmiş sayma. Test listesinden yalnızca göreve karşılık gelen gerçek testleri belirle.

~~~powershell
unity command script recompile --wait
unity command test list
~~~

3. Aşağıdaki iki örnekte TEST_ADI kısmını gerçek listeden gelen test veya sınıf adıyla değiştir. Gereken grupları sırayla çalıştır. Komut adlarını ve parametreleri kurulu sürümle karşılaştır.

~~~powershell
unity command test run --mode editor --filter TEST_ADI
unity command test run --mode playmode --filter TEST_ADI --async-tests true --wait
~~~

EditMode ile C# kurallarını, PlayMode ile sahne ve zaman davranışını kontrol et. Bir derleme, bir test çalışması ve cihaz testi üç ayrı kanıttır. Komutun başlatılmış olması bitiş kanıtı sağlamaz. Zaman aşımında ikinci koşu başlatmadan ilk işlemin durumunu kontrol et. Geçersiz filtre, boş sonuç ve atlanmış zorunlu test onay alamaz. Son değişiklikten önceki sonuçlar geçersizdir.

## Bağlantı yoksa

Unity Editor içinde Window > General > Test Runner yolunu izle. EditMode ve PlayMode sekmelerinde ilgili testi seç. Testler görünmüyorsa kurulu Unity Test Framework'ü, test assembly bağlantılarını ve test keşfini kontrol et. Sonuç özetini ve başarısız test adını kaydet. Kullanıcının koşturduğu denemeyi manuel kanıt olarak işaretle. Oyun hissi için gerçek telefonda bir dokunma denemesi gerekir.

## Kaynaklar

- [Unity’nin Antigravity eklentisi](https://docs.unity.com/en-us/ai/unity-plugin/antigravity)
- [Unity Pipeline paketi](https://docs.unity.com/en-us/unity-cli/unity-pipeline/unity-pipeline-package)
- [Unity CLI ve editör komutları](https://docs.unity.com/en-us/unity-cli/reference/editor-project-commands)
- [Unity’nin Pipeline komut örnekleri](https://github.com/Unity-Technologies/skills/blob/main/skills/unity-pipeline/SKILL.md)
- [Unity Test Runner](https://docs.unity3d.com/Packages/com.unity.test-framework@1.4/manual/getting-started.html)

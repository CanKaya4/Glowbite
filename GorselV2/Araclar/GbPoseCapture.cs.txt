// İsteğe bağlı Unity 6 geliştirme örneği. Doğrulanmadan üretim projesine eklenmez.
// Var olan sunum sürücüsünün değerlendirmesinden hemen sonra bir kare için
// StartCoroutine(GbPoseCapture.Take(runFolder, requestedMs, actualMs)) çağır.
// Aynı karede birden çok poz istenmez. Perf ölçümü ile birlikte çalıştırılmaz.
#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.IO;
using System.Collections;
using System.Globalization;
using UnityEngine;
namespace Glowbite.VisualLab
{
    public static class GbPoseCapture
    {
        public static IEnumerator Take(string runFolder, int requestedMs, double actualMs)
        {
            if (requestedMs < 0 || double.IsNaN(actualMs) || double.IsInfinity(actualMs) ||
                actualMs < 0 || string.IsNullOrWhiteSpace(runFolder))
                throw new ArgumentException("Poz veya koşu bilgisi geçersiz");
            foreach (char c in runFolder)
                if (!(char.IsLetterOrDigit(c) || c == '-' || c == '_'))
                    throw new ArgumentException("Tek bir koşu adı gerekli");
            int frame = Time.frameCount;
            yield return new WaitForEndOfFrame();
            if (frame != Time.frameCount)
                throw new InvalidOperationException("Poz ve çıktı farklı karelerde");
            #if UNITY_EDITOR
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            #else
            string root = Application.persistentDataPath;
            #endif
            string folder = Path.Combine(root, "GorselKanit", "06", runFolder);
            Directory.CreateDirectory(folder);
            string file = Path.Combine(folder, "poz-" + requestedMs + ".png");
            if (File.Exists(file)) throw new IOException("Yeni koşu adı seç");
            Texture2D image = ScreenCapture.CaptureScreenshotAsTexture();
            if (!image) throw new InvalidOperationException("Ekran okunamadı");
            try
            {
                byte[] bytes = image.EncodeToPNG();
                using (var stream = new FileStream(file, FileMode.CreateNew, FileAccess.Write))
                    stream.Write(bytes, 0, bytes.Length);
                var data = string.Format(CultureInfo.InvariantCulture,
                    "{0},{1:F4},{2},{3},{4}\n",requestedMs,actualMs,frame,image.width,image.height);
                File.AppendAllText(Path.Combine(folder, "poz.csv"),data);
            }
            finally { UnityEngine.Object.Destroy(image); }
        }
    }
}
#endif

using System;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Dosyasız, deterministik (sabit tohumlu) ve tıkırtısız 44.1 kHz mono prosedürel ses üreticisi.
    /// Tüm klipler başlangıç ve bitişte yumuşatılır; telefon hoparlöründe de okunur gövde üretir.
    /// </summary>
    public static class SesSentezleyici
    {
        private const int Hz = 44100;

        /// <summary>Alçalan sinüs gövde + kısa gürültü + isteğe bağlı uyumsuz metal tınısı.</summary>
        public static AudioClip TokSes(string ad, float sure, float basHz, float sonHz, float sonum, float gurultu, float metal)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(sure * Hz));
            var v = new float[n];
            var rnd = new System.Random(ad.GetHashCode());
            float faz = 0f, alcak = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                faz += Mathf.Lerp(sonHz, basHz, Mathf.Exp(-t * 26f)) / Hz;
                alcak += (Gurultu(rnd) - alcak) * 0.22f;
                float s = Mathf.Sin(faz * Mathf.PI * 2f) * Mathf.Exp(-t * sonum) + alcak * gurultu * 2.2f * Mathf.Exp(-t * 70f);
                if (metal > 0f)
                {
                    s += metal * Mathf.Exp(-t * 30f) * (Mathf.Sin(t * 641f * 6.2832f) + 0.7f * Mathf.Sin(t * 1187f * 6.2832f) + 0.4f * Mathf.Sin(t * 1933f * 6.2832f)) * 0.5f;
                }
                v[i] = (float)Math.Tanh(s * 1.5f) * 0.85f * Zarf(t, sure, 0.001f, 0.01f);
            }
            return KlipOlustur(ad, v);
        }

        /// <summary>Yaylı mantar: basılınca çöken tok gövde, bırakınca yukarı kayıp sönen yay.</summary>
        public static AudioClip MantarYay(int v)
        {
            const float Sure = 0.46f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            var rnd = new System.Random(7300 + v * 61);
            float faz = 0f, alt = 0f, alcak = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz, u = t / Sure;
                // Yay: 92'den 215 Hz'e çıkar, titreşimi sönerek yavaşlar.
                float hz = Mathf.Lerp(92f, 215f + v * 14f, 1f - Mathf.Exp(-t * 9f)) * (1f + 0.16f * Mathf.Exp(-t * 6f) * Mathf.Sin(t * 128f));
                faz += hz / Hz;
                alt += Mathf.Lerp(52f, 104f, Mathf.Exp(-t * 34f)) / Hz;
                alcak += (Gurultu(rnd) - alcak) * 0.10f;
                float yay = (Mathf.Sin(faz * 6.2832f) + 0.28f * Mathf.Sin(faz * 12.566f)) * Mathf.Exp(-t * 7.2f) * Mathf.Clamp01(t / 0.018f);
                float govde = Mathf.Sin(alt * 6.2832f) * Mathf.Exp(-t * 17f);
                float hava = alcak * 1.7f * Mathf.Exp(-t * 26f);
                d[i] = (float)Math.Tanh((yay * 0.72f + govde * 0.95f + hava) * 1.35f) * 0.84f * Zarf(t, Sure, 0.002f, 0.05f);
            }
            return KlipOlustur("MantarYay_" + v, d);
        }

        /// <summary>Koşucu: tam 0,35 sn yukarı tırmanan böcek tıslaması.</summary>
        public static AudioClip KosucuTislama(int v)
        {
            const float Sure = 0.35f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            var rnd = new System.Random(4100 + v * 97);
            float lp = 0f, bp = 0f, y1 = 0f;
            float tepeF = 3400f + v * 260f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                float u = t / Sure;
                float freq = Mathf.Lerp(1400f, tepeF, u * u);
                float f = 2f * Mathf.Sin(Mathf.PI * Mathf.Min(freq, 7000f) / Hz);
                float g = Gurultu(rnd);
                float hp = g - lp - 0.55f * bp;
                bp += f * hp;
                lp += f * bp;
                y1 += 0.35f * (bp - y1);
                float mod = 0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * (46f + v * 6f) * t);
                float zarf = Mathf.Pow(Mathf.Clamp01(u / 0.14f), 0.7f) * Mathf.Clamp01((1f - u) / 0.18f);
                d[i] = (float)Math.Tanh(y1 * mod * zarf * 2.2f) * 0.75f * Zarf(t, Sure, 0.004f, 0.025f);
            }
            return KlipOlustur("KosucuTislama_" + v, d);
        }

        /// <summary>Tüküren: ıslak köpüklü asit atışı.</summary>
        public static AudioClip AsitAtis(int v)
        {
            const float Sure = 0.24f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            var rnd = new System.Random(5200 + v * 131);
            float faz = 0f, g1 = 0f, g2 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                float u = t / Sure;
                float hz = Mathf.Lerp(260f, 640f + v * 50f, Mathf.Sin(u * Mathf.PI)) * (1f + 0.12f * Mathf.Sin(t * 90f));
                faz += hz / Hz;
                float viyk = Mathf.Sin(faz * 6.2832f) * Mathf.Exp(-t * 11f);
                g1 += (Gurultu(rnd) - g1) * 0.28f;
                g2 += (g1 - g2) * 0.28f;
                float kopuk = g2 * (0.4f + 0.6f * Mathf.Abs(Mathf.Sin(t * 115f))) * Mathf.Exp(-t * 9f) * 2.1f;
                d[i] = (float)Math.Tanh((viyk * 0.65f + kopuk * 0.75f) * 1.4f) * 0.8f * Zarf(t, Sure, 0.003f, 0.03f);
            }
            return KlipOlustur("AsitAtis_" + v, d);
        }

        /// <summary>Tüküren: asit damlasının yere çarpma/cızırdama sesi.</summary>
        public static AudioClip AsitCarpma(int v)
        {
            const float Sure = 0.26f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            var rnd = new System.Random(5600 + v * 149);
            float faz = 0f, lp = 0f, hp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                faz += Mathf.Lerp(110f, 240f + v * 20f, Mathf.Exp(-t * 18f)) / Hz;
                float plop = Mathf.Sin(faz * 6.2832f) * Mathf.Exp(-t * 20f) * 0.7f;
                float g = Gurultu(rnd);
                lp += (g - lp) * 0.45f;
                hp = g - lp;
                float cizirti = hp * Mathf.Exp(-t * 8.5f) * 0.85f;
                d[i] = (float)Math.Tanh((plop + cizirti) * 1.45f) * 0.78f * Zarf(t, Sure, 0.002f, 0.04f);
            }
            return KlipOlustur("AsitCarpma_" + v, d);
        }

        /// <summary>XP kristali: parlak kristal/cam marimba tınısı (combo perde ile yukarı çıkar).</summary>
        public static AudioClip XpKristal()
        {
            const float Sure = 0.18f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            const float F = 880f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                float s = Mathf.Sin(t * F * 6.2832f) * Mathf.Exp(-t * 17f)
                        + 0.42f * Mathf.Sin(t * F * 2f * 6.2832f) * Mathf.Exp(-t * 25f)
                        + 0.18f * Mathf.Sin(t * F * 3.01f * 6.2832f) * Mathf.Exp(-t * 36f);
                d[i] = (float)Math.Tanh(s * 1.15f) * 0.76f * Zarf(t, Sure, 0.002f, 0.025f);
            }
            return KlipOlustur("XpKristal", d);
        }

        /// <summary>Fener Tüfeği: keskin fener-ark çıtlaması + sıcak elektrik tınısı.</summary>
        public static AudioClip TufekAtis(int v)
        {
            const float Sure = 0.15f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            var rnd = new System.Random(6100 + v * 73);
            float faz = 0f, g1 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                faz += Mathf.Lerp(170f, 1250f + v * 110f, Mathf.Exp(-t * 38f)) / Hz;
                float govde = Mathf.Sin(faz * 6.2832f) * Mathf.Exp(-t * 26f);
                g1 += (Gurultu(rnd) - g1) * 0.55f;
                float ark = g1 * Mathf.Exp(-t * 48f) * 1.1f;
                float tin = Mathf.Sin(t * (2150f + v * 180f) * 6.2832f) * Mathf.Exp(-t * 42f) * 0.25f;
                d[i] = (float)Math.Tanh((govde * 0.75f + ark + tin) * 1.55f) * 0.78f * Zarf(t, Sure, 0.001f, 0.015f);
            }
            return KlipOlustur("TufekAtis_" + v, d);
        }

        /// <summary>Fener Tüfeği darbe: ince camgöbeği elektrik çıtırtısı.</summary>
        public static AudioClip TufekIsabet(int v)
        {
            const float Sure = 0.11f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            var rnd = new System.Random(6250 + v * 61);
            float g1 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                g1 += (Gurultu(rnd) - g1) * 0.65f;
                float s = g1 * Mathf.Exp(-t * 52f) * 1.1f
                        + Mathf.Sin(t * (1480f + v * 140f) * 6.2832f) * Mathf.Exp(-t * 44f) * 0.45f
                        + Mathf.Sin(t * 260f * 6.2832f) * Mathf.Exp(-t * 36f) * 0.4f;
                d[i] = (float)Math.Tanh(s * 1.4f) * 0.72f * Zarf(t, Sure, 0.001f, 0.015f);
            }
            return KlipOlustur("TufekIsabet_" + v, d);
        }

        /// <summary>Tohum Asası: organik botanik "pof/pop" atış sesi.</summary>
        public static AudioClip TohumAtis(int v)
        {
            const float Sure = 0.16f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            var rnd = new System.Random(6400 + v * 89);
            float faz = 0f, g1 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                faz += Mathf.Lerp(540f + v * 35f, 220f, Mathf.Exp(-t * 30f)) / Hz;
                float pop = Mathf.Sin(faz * 6.2832f) * Mathf.Exp(-t * 22f);
                g1 += (Gurultu(rnd) - g1) * 0.24f;
                float hava = g1 * Mathf.Exp(-t * 38f) * 0.9f;
                d[i] = (float)Math.Tanh((pop * 0.85f + hava) * 1.35f) * 0.78f * Zarf(t, Sure, 0.002f, 0.02f);
            }
            return KlipOlustur("TohumAtis_" + v, d);
        }

        /// <summary>Tohum Asası darbe: taze spor patlaması.</summary>
        public static AudioClip TohumIsabet(int v)
        {
            const float Sure = 0.14f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            var rnd = new System.Random(6550 + v * 67);
            float faz = 0f, g1 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                faz += Mathf.Lerp(320f, 760f + v * 60f, Mathf.Exp(-t * 28f)) / Hz;
                float s = Mathf.Sin(faz * 6.2832f) * Mathf.Exp(-t * 26f) * 0.65f;
                g1 += (Gurultu(rnd) - g1) * 0.35f;
                s += g1 * Mathf.Exp(-t * 32f) * 1.0f;
                d[i] = (float)Math.Tanh(s * 1.3f) * 0.75f * Zarf(t, Sure, 0.002f, 0.02f);
            }
            return KlipOlustur("TohumIsabet_" + v, d);
        }

        /// <summary>Işık Eldiveni: hafif sıkı kinetik tokat veya 3. vuruş ağır enerji darbesi.</summary>
        public static AudioClip EldivenYumruk(int v, bool agir)
        {
            float sure = agir ? 0.25f : 0.14f;
            int n = Mathf.RoundToInt(sure * Hz);
            var d = new float[n];
            var rnd = new System.Random((agir ? 6800 : 6700) + v * 83);
            float faz = 0f, g1 = 0f;
            float basHz = agir ? 210f + v * 15f : 280f + v * 25f;
            float sonHz = agir ? 52f : 92f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                faz += Mathf.Lerp(sonHz, basHz, Mathf.Exp(-t * (agir ? 20f : 32f))) / Hz;
                float govde = Mathf.Sin(faz * 6.2832f) * Mathf.Exp(-t * (agir ? 12f : 24f));
                g1 += (Gurultu(rnd) - g1) * (agir ? 0.42f : 0.50f);
                float tok = g1 * Mathf.Exp(-t * (agir ? 36f : 55f)) * (agir ? 1.5f : 1.1f);
                float isik = agir ? Mathf.Sin(t * 940f * 6.2832f) * Mathf.Exp(-t * 20f) * 0.28f : 0f;
                d[i] = (float)Math.Tanh((govde + tok + isik) * (agir ? 1.7f : 1.4f)) * 0.84f * Zarf(t, sure, 0.001f, 0.02f);
            }
            return KlipOlustur((agir ? "EldivenAgir_" : "EldivenHafif_") + v, d);
        }

        /// <summary>Kök Sopası savurma (klip yoksa fallback): kalın odunsu hava.</summary>
        public static AudioClip SopaSavurma(int v)
        {
            const float Sure = 0.24f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            var rnd = new System.Random(6950 + v * 53);
            float lp = 0f, bp = 0f, y1 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                float zarf = t < 0.09f ? Mathf.Pow(t / 0.09f, 2f) : Mathf.Pow(1f - (t - 0.09f) / 0.15f, 1.8f);
                float f = 2f * Mathf.Sin(Mathf.PI * Mathf.Lerp(260f, 680f + v * 50f, zarf) / Hz);
                float hp = Gurultu(rnd) - lp - 0.75f * bp;
                bp += f * hp;
                lp += f * bp;
                y1 += 0.15f * (bp - y1);
                d[i] = (float)Math.Tanh(y1 * zarf * 2.4f) * 0.78f * Zarf(t, Sure, 0.003f, 0.02f);
            }
            return KlipOlustur("SopaSavurma_" + v, d);
        }

        /// <summary>Kök Sopası darbe (klip yoksa fallback): derin odunsu/toprak vuruş.</summary>
        public static AudioClip SopaDarbe(int v) =>
            TokSes("SopaDarbe_" + v, 0.22f, 138f + v * 10f, 54f, 17f, 0.36f, 0.06f);

        /// <summary>Seviye kartı açılışı: tok parşömen/cam vuruşu.</summary>
        public static AudioClip KartAcilis()
        {
            const float Sure = 0.14f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            var rnd = new System.Random(7301);
            float faz = 0f, g1 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                faz += Mathf.Lerp(145f, 260f, Mathf.Exp(-t * 28f)) / Hz;
                float govde = Mathf.Sin(faz * 6.2832f) * Mathf.Exp(-t * 22f) * 0.75f;
                g1 += (Gurultu(rnd) - g1) * 0.32f;
                float cit = g1 * Mathf.Exp(-t * 60f) * 0.55f;
                d[i] = (float)Math.Tanh((govde + cit) * 1.45f) * 0.78f * Zarf(t, Sure, 0.002f, 0.02f);
            }
            return KlipOlustur("KartAcilis", d);
        }

        /// <summary>Altın Ateşböceği: iki vuruşlu küçük pirinç çan.</summary>
        public static AudioClip AltinCan()
        {
            // Küçük pirinç çan: uyumsuz üst sesler hızla söner, sıcak temel ses kısa süre asılı kalır.
            const float Sure = 0.85f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            float[] oran = { 1f, 2.01f, 2.76f, 4.07f };
            float[] guc = { 0.50f, 0.24f, 0.15f, 0.07f };
            float[] sonum = { 4.2f, 6.5f, 9.5f, 15f };
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz, s = 0f;
                for (int k = 0; k < oran.Length; k++)
                {
                    s += Mathf.Sin(t * 880f * oran[k] * 6.2832f) * guc[k] * Mathf.Exp(-t * sonum[k]);
                    // İkinci, dörtlü yukarıdaki vuruş 70 ms sonra gelir: "tın-tın".
                    float t2 = t - 0.07f;
                    if (t2 > 0f) s += Mathf.Sin(t2 * 1174.66f * oran[k] * 6.2832f) * guc[k] * 0.8f * Mathf.Exp(-t2 * sonum[k]);
                }
                d[i] = (float)Math.Tanh(s * 0.9f) * 0.72f * Zarf(t, Sure, 0.002f, 0.20f);
            }
            return KlipOlustur("AltinCan", d);
        }

        /// <summary>Kuşatma tamamlanınca çalan sıcak, rahatlatıcı Dmaj7 akoru.</summary>
        public static AudioClip KusatmaAkor()
        {
            const float Sure = 1.15f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            float[] notalar = { 293.66f, 369.99f, 440.00f, 554.37f };
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                float s = 0f;
                for (int k = 0; k < notalar.Length; k++)
                {
                    float f = notalar[k];
                    float notaZarf = Mathf.Exp(-t * (2.1f + k * 0.25f));
                    s += (Mathf.Sin(t * f * 6.2832f) + 0.16f * Mathf.Sin(t * f * 2f * 6.2832f)) * notaZarf * 0.28f;
                }
                lp += (s - lp) * 0.35f;
                d[i] = (float)Math.Tanh(lp * 1.2f) * 0.76f * Zarf(t, Sure, 0.035f, 0.22f);
            }
            return KlipOlustur("KusatmaAkor", d);
        }

        /// <summary>Evrim töreni: sıcak derin pirinç gövde ve yükselen beşli/oktav kristal çınlama (~0,95 sn).</summary>
        public static AudioClip EvrimToreni()
        {
            const float Sure = 0.95f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            float[] notalar = { 220f, 330f, 440f, 659.25f };
            float[] gecikme = { 0f, 0.06f, 0.14f, 0.22f };
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                float s = Mathf.Sin(t * 110f * 6.2832f) * Mathf.Exp(-t * 4.5f) * 0.42f;
                for (int k = 0; k < notalar.Length; k++)
                {
                    float tk = t - gecikme[k];
                    if (tk <= 0f) continue;
                    float f = notalar[k];
                    s += (Mathf.Sin(tk * f * 6.2832f) + 0.25f * Mathf.Sin(tk * f * 2.01f * 6.2832f)) * Mathf.Exp(-tk * (3.2f + k * 0.4f)) * 0.28f;
                }
                d[i] = (float)Math.Tanh(s * 1.2f) * 0.80f * Zarf(t, Sure, 0.008f, 0.18f);
            }
            return KlipOlustur("EvrimToreni", d);
        }

        /// <summary>Boss (Tokmak) ölümü: ağır tok düşüş patlaması ve sıcak zafer çanı yankısı (~0,90 sn).</summary>
        public static AudioClip BossOlum()
        {
            const float Sure = 0.92f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            var rnd = new System.Random(8842);
            float faz = 0f, alcak = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                faz += Mathf.Lerp(42f, 148f, Mathf.Exp(-t * 16f)) / Hz;
                alcak += (Gurultu(rnd) - alcak) * 0.18f;
                float bas = Mathf.Sin(faz * 6.2832f) * Mathf.Exp(-t * 5.2f) * 0.72f;
                float gurultu = alcak * Mathf.Exp(-t * 7.5f) * 0.78f;
                float can = t > 0.10f ? (Mathf.Sin((t - 0.10f) * 587.33f * 6.2832f) + 0.35f * Mathf.Sin((t - 0.10f) * 880f * 6.2832f)) * Mathf.Exp(-(t - 0.10f) * 3.8f) * 0.32f : 0f;
                d[i] = (float)Math.Tanh((bas + gurultu + can) * 1.35f) * 0.84f * Zarf(t, Sure, 0.003f, 0.18f);
            }
            return KlipOlustur("BossOlum", d);
        }

        /// <summary>Buhar Patlaması: tok basınç ve yumuşak filtrelenmiş buhar tıslaması.</summary>
        public static AudioClip BuharPatlamasi()
        {
            const float Sure = 0.42f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            var rnd = new System.Random(9101);
            float faz = 0f, lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                faz += Mathf.Lerp(58f, 165f, Mathf.Exp(-t * 18f)) / Hz;
                float bas = Mathf.Sin(faz * 6.2832f) * Mathf.Exp(-t * 10f) * 0.75f;
                float g = Gurultu(rnd);
                lp += (g - lp) * Mathf.Lerp(0.45f, 0.12f, t / Sure);
                float buhar = lp * Mathf.Exp(-t * 4.8f) * 1.15f;
                d[i] = (float)Math.Tanh((bas + buhar) * 1.35f) * 0.82f * Zarf(t, Sure, 0.002f, 0.08f);
            }
            return KlipOlustur("BuharPatlamasi", d);
        }

        /// <summary>Buz Kırığı: keskin kristal çatlama ve yüksek armonik buz kıymığı tınısı.</summary>
        public static AudioClip BuzKirigi()
        {
            const float Sure = 0.34f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            var rnd = new System.Random(9203);
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                float g = Gurultu(rnd);
                lp += (g - lp) * 0.65f;
                float cat = (g - lp) * Mathf.Exp(-t * 28f) * 1.35f;
                float kristal = (Mathf.Sin(t * 1560f * 6.2832f) + 0.6f * Mathf.Sin(t * 2410f * 6.2832f) + 0.35f * Mathf.Sin(t * 3620f * 6.2832f))
                    * Mathf.Exp(-t * 14f) * 0.45f;
                float tok = Mathf.Sin(t * 210f * 6.2832f) * Mathf.Exp(-t * 24f) * 0.42f;
                d[i] = (float)Math.Tanh((cat + kristal + tok) * 1.35f) * 0.82f * Zarf(t, Sure, 0.001f, 0.05f);
            }
            return KlipOlustur("BuzKirigi", d);
        }

        /// <summary>Harlama: sıcak, dolgun tok alev patlaması.</summary>
        public static AudioClip HarlamaPatlama()
        {
            const float Sure = 0.32f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            var rnd = new System.Random(9307);
            float faz = 0f, lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                faz += Mathf.Lerp(74f, 220f, Mathf.Exp(-t * 22f)) / Hz;
                lp += (Gurultu(rnd) - lp) * 0.26f;
                float bas = Mathf.Sin(faz * 6.2832f) * Mathf.Exp(-t * 11f) * 0.72f;
                float alev = lp * Mathf.Exp(-t * 6.5f) * 1.25f;
                d[i] = (float)Math.Tanh((bas + alev) * 1.4f) * 0.80f * Zarf(t, Sure, 0.002f, 0.06f);
            }
            return KlipOlustur("HarlamaPatlama", d);
        }

        /// <summary>Birleşim akoru: çift katmanlı sıcak pirinç ve parlak kristal.</summary>
        public static AudioClip BirlesimAkoru()
        {
            const float Sure = 0.88f;
            int n = Mathf.RoundToInt(Sure * Hz);
            var d = new float[n];
            float[] notalar = { 261.63f, 329.63f, 392.00f, 523.25f, 783.99f };
            float[] gecikme = { 0f, 0.04f, 0.09f, 0.14f, 0.20f };
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                float s = 0f;
                for (int k = 0; k < notalar.Length; k++)
                {
                    float tk = t - gecikme[k];
                    if (tk <= 0f) continue;
                    s += (Mathf.Sin(tk * notalar[k] * 6.2832f) + 0.22f * Mathf.Sin(tk * notalar[k] * 2f * 6.2832f)) * Mathf.Exp(-tk * (3.8f + k * 0.35f)) * 0.25f;
                }
                d[i] = (float)Math.Tanh(s * 1.2f) * 0.80f * Zarf(t, Sure, 0.005f, 0.15f);
            }
            return KlipOlustur("BirlesimAkoru", d);
        }

        /// <summary>UI tık klibi atanmamışsa kullanılacak kısa pirinç tık.</summary>
        public static AudioClip UiTikFallback() =>
            TokSes("UiTikFallback", 0.06f, 680f, 420f, 65f, 0.15f, 0.45f);

        private static float Gurultu(System.Random r) => (float)(r.NextDouble() * 2.0 - 1.0);

        private static float Zarf(float t, float sure, float atak, float sonum) =>
            Mathf.Min(1f, t / atak) * Mathf.Min(1f, (sure - t) / sonum);

        private static AudioClip KlipOlustur(string ad, float[] veri)
        {
            AudioClip klip = AudioClip.Create(ad, veri.Length, 1, Hz, false);
            klip.SetData(veri, 0);
            return klip;
        }
    }
}

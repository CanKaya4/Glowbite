using System.Collections.Generic;
using System.Text.RegularExpressions;
using Glowbite.Simulasyon;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Orman kart ekranının kısa etki satırları. Süslü parantez içi kalın sıcak altın yazılır.
    /// Kural ve sayı simülasyondadır; menü 23 her sayının özgün etkide de geçtiğini denetler.
    /// </summary>
    public static class KartMetni
    {
        private const string Ac = "<b><color=#FFC45C>", Kapa = "</color></b>";

        private static readonly Dictionary<string, string> Kisa = new Dictionary<string, string>
        {
            ["K1"] = "Azami can {+25} artar ve hemen dolar",
            ["K2"] = "Her {8 sn}'de {+10 KALKAN} açar",
            ["K3"] = "Vurulunca çevrene {18 HASAR} diken saçar",
            ["K4"] = "Kalkan varken ana silah {+%15 HASAR} vurur",
            ["K5"] = "Her {6 sn}'de küçükleri iter, {10 HASAR} verir",
            ["N1"] = "Ana silah {%20} daha hızlı vurur",
            ["N2"] = "Her vuruşta {+10 HASAR} ek ok fırlar",
            ["N3"] = "Ek ok yakındaki düşmana {%65} güçle seker",
            ["N4"] = "Her {3.} ek okta {%70} güçlü ikinci ok çıkar",
            ["N5"] = "Aynı hedefe {3.} ok {+18 HASAR} patlatır",
            ["P1"] = "Pırpır sahaya iner, saniyede {14 HASAR} vurur",
            ["P2"] = "Pırpır her {3.} atışta ikinciye {%75} vurur",
            ["P4"] = "Pırpır {%20} daha sık saldırır",
            ["M1"] = "Yakın gruba {30 HASAR} biçen yay savurur",
            ["M2"] = "Yay {+0,7 m} uzar ve {150°} genişler",
            ["M3"] = "Yayın ucundaki düşman {+%35 HASAR} alır",
            ["M4"] = "Her {2.} yay iter, irilere {+8 HASAR} vurur",
            ["M5"] = "Yay Bıçağı her {1 sn}'de bir savrulur",
            ["E1"] = "Yanına {6 sn}'de bir kule kurar, {10 HASAR} atar",
            ["E2"] = "Kule kurulunca küçükleri {0,8 m} kendine çeker",
            ["E3"] = "Kule her {4.} atışta {İKİ YAN OK} yollar",
            ["E4"] = "Kule menzili {+1,5 m} uzar, ilk ok deler",
            ["E5"] = "Taşınan kule eski yerde {20 HASAR} patlatır",
            ["Z1"] = "İsabet {2 sn} dondurup {%15 YAVAŞLATIR}",
            ["Z2"] = "İşaretliye {2 sn}'de bir {10 ŞİMŞEK} çakar",
            ["Z3"] = "Şimşek ikinciye sıçrayıp {8 HASAR} verir",
            ["Z4"] = "Ölen işaretli {1 sn} buz izi bırakır",
            ["Z5"] = "Her {4.} işarette çevreye {16 HASAR} dolu yağar",
            ["F1"] = "Çevrende {2 FENER} döner, değene {16 HASAR} verir",
            ["F2"] = "Yörüngeye {+1 FENER} ekler, her biri {20 HASAR} vurur",
            ["F3"] = "Yörünge {+0,7 m} genişler, dönüş {%35} hızlanır",
            ["F4"] = "Çarpan fener böceği {1,4 m} geri savurur",
            ["A1"] = "Vuruşların düşmanı {3 sn} yakıp {6 HASAR} vurur",
            ["A2"] = "Yanan ölü ateşi {2} komşusuna geçirir",
            ["A3"] = "{3} yanma biriken patlar, çevreye {28 HASAR} verir"
        };

        public static string Etki(KartVerisi kart) => Kisa.TryGetValue(kart.Id, out string m)
            ? m.Replace("{", Ac).Replace("}", Kapa)
            : Regex.Replace(kart.Etki, @"[+%]*\d+(,\d+)?", Ac + "$0" + Kapa);

        /// <summary>Kısa metindeki sayı özgün etkide yoksa kartın adını döndürür; hepsi uyuyorsa null.</summary>
        public static string Uyusmayan()
        {
            foreach (KartVerisi k in DalgaSavasSimulasyonu.TumKartlar)
            {
                if (!Kisa.TryGetValue(k.Id, out string m)) return k.Id + " kisa metni yok";
                foreach (Match s in Regex.Matches(m, @"\d+(,\d+)?"))
                    if (!Regex.IsMatch(k.Etki, @"(?<![\d,])" + Regex.Escape(s.Value) + @"(?![\d]|,\d)")) return k.Id + ": " + s.Value;
            }
            return null;
        }
    }
}

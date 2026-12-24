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
            ["K1"] = "{+25 CAN}, hemen dolar", ["K2"] = "{8 sn}'de bir {+10 KALKAN}", ["K3"] = "Vurulunca çevreye {18 HASAR}",
            ["K4"] = "Kalkan varken {+%15 HASAR}", ["K5"] = "{6 sn}'de bir iter, {10 HASAR} verir",
            ["N1"] = "Ana silah {%20 HIZLI} vurur", ["N2"] = "Her vuruşta ek ok: {+10 HASAR}", ["N3"] = "Yakındaki düşmana {%65 SEKME}",
            ["N4"] = "Her {3.} iğnede ikinci ok: {%70 GÜÇ}", ["N5"] = "Aynı hedefe {3.} iğne {+18 HASAR}",
            ["P1"] = "Pırpır iner, saniyede {14 HASAR}", ["P2"] = "Her {3.} saldırı ikinci hedefe {%75 GÜÇ}", ["P4"] = "Pırpır {%20 HIZLI} saldırır",
            ["M1"] = "Çevreni biçen yay: {30 HASAR}", ["M2"] = "Yay {+0,7 m} uzar, {150°} açılır", ["M3"] = "Yayın ucunda {+%35 HASAR}",
            ["M4"] = "Her {2.} yay iter, irilere {+8 HASAR}", ["M5"] = "Yay {1 sn}'de bir döner",
            ["E1"] = "{6 sn}'de bir kule, atışı {10 HASAR}", ["E2"] = "Kule yakındakileri {0,8 m ÇEKER}", ["E3"] = "Kule her {4.} atışta {İKİ YAN OK} yollar",
            ["E4"] = "Kule {+1,5 m MENZİL}, ilk mermi deler", ["E5"] = "Taşınan kule patlar: {20 HASAR}",
            ["Z1"] = "İsabet {2 sn} işaretler, {%15 YAVAŞLATIR}", ["Z2"] = "İşaretliye {2 sn}'de bir {10 HASAR}", ["Z3"] = "Kıvılcım ikinciye sıçrar: {8 HASAR}",
            ["Z4"] = "Ölen işaretli {1 sn YAVAŞLATAN} iz bırakır", ["Z5"] = "Her {4.} işarette çevreye {16 HASAR}"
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

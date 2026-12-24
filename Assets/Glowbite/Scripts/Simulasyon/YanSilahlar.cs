namespace Glowbite.Simulasyon
{
    /// <summary>Koşu başında seçilebilen yan silahlar.</summary>
    public enum YanSilahTuru
    {
        YayBicagi = 0,
        CepKulesi = 1,
        DonenFenerler = 2
    }

    /// <summary>Yan silah tanımı: kök kart, dal kodu ve arayüz metni.</summary>
    public sealed class YanSilahTanimi
    {
        public readonly YanSilahTuru Tur;
        public readonly string Id;
        public readonly string Dal;
        public readonly string KokKartId;
        public readonly string Ad;
        public readonly string KisaAciklama;

        public YanSilahTanimi(YanSilahTuru tur, string id, string dal, string kokKartId, string ad, string kisaAciklama)
        {
            Tur = tur;
            Id = id;
            Dal = dal;
            KokKartId = kokKartId;
            Ad = ad;
            KisaAciklama = kisaAciklama;
        }
    }

    /// <summary>Koşu başında seçilebilen üç yan silah. Hepsi başlangıçtan açıktır.</summary>
    public static class YanSilahlar
    {
        public static readonly YanSilahTanimi[] Tumu =
        {
            new YanSilahTanimi(YanSilahTuru.YayBicagi, "yayBicagi", "M", "M1", "Yay Bıçağı", "Yakına geleni biçer"),
            new YanSilahTanimi(YanSilahTuru.CepKulesi, "cepKulesi", "E", "E1", "Cep Kulesi", "Arkanı kollar"),
            new YanSilahTanimi(YanSilahTuru.DonenFenerler, "donenFenerler", "F", "F1", "Dönen Fenerler", "Etrafında ışık halkası")
        };

        public static YanSilahTanimi Bul(YanSilahTuru tur)
        {
            int i = (int)tur;
            return i >= 0 && i < Tumu.Length ? Tumu[i] : Tumu[0];
        }

        public static string Dal(YanSilahTuru tur) => Bul(tur).Dal;

        public static string KokKart(YanSilahTuru tur) => Bul(tur).KokKartId;

        public static bool YanSilahDaliMi(string dal) => dal == "M" || dal == "E" || dal == "F";
    }
}

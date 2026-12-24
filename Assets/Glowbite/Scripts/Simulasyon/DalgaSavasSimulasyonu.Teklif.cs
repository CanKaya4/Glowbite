using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    // Kart teklifi: Docs/09_Secimler.md, 12_Evrim.md, kurallar.json "draft" (pin > catchup > alternative > need).
    public sealed partial class DalgaSavasSimulasyonu
    {
        /// <summary>Bu canın altında savunma kartı ihtiyaç sayılır.</summary>
        public const float IhtiyacCanOrani = 0.35f;
        /// <summary>Bu kadar karttan sonra ana evrim yoksa (4. seçim) evrim yolu gösterilir.</summary>
        public const int KurtarmaSecimEsigi = 3;
        /// <summary>Ana evrimi olan sekiz dal; hiçbiri başlanmadıysa kurtarma sırasıyla ilki.</summary>
        private static readonly string[] EvrimDallari = { "M", "P", "N", "E", "Z", "K", "F", "A" };

        /// <summary>Sabitlenen yolu başlatan kart; sabitleme yoksa null.</summary>
        public string SabitKartId { get; private set; }
        public string SabitDal => SabitKartId?.Substring(0, 1);
        /// <summary>Sabitleme ilk kart alındıktan sonra ücretsizdir.</summary>
        public bool SabitlenebilirMi => Durum == SavasDurumu.KartSecimi && _secimSirasi.Count > 0;

        private string _kurtarmaKartId;

        /// <summary>Bu kart geciken evrime yol göstersin diye mi teklifte?</summary>
        public bool KurtarmaKartiMi(string kartId) => kartId == _kurtarmaKartId;

        /// <summary>Ekrandaki kartın yolunu sabitler; aynı yola ikinci dokunuş sabitlemeyi kaldırır.</summary>
        public bool YolSabitle(string kartId)
        {
            if (!SabitlenebilirMi || !TeklifteMi(kartId)) return false;
            SabitKartId = SabitDal == kartId.Substring(0, 1) ? null : kartId;
            return true;
        }

        private void KartTeklifiHazirla()
        {
            if (_kartTeklifSayisi == 0)
            {
                SunulanKartlar.Clear();
                _kurtarmaKartId = null;
                TeklifeEkle("K1");
                TeklifeEkle("N1");
                TeklifeEkle("P1");
            }
            else
            {
                KuralTeklifiDoldur(null, !YanSilahSecimiAktif && _kartTeklifSayisi == 1, null);
            }
            _kartTeklifSayisi++;
        }

        /// <summary>Tek yenileme hakkını kullanır. Sabit yolun kartı yerinde kalır, diğerleri değişir.</summary>
        public bool KartlariYenile()
        {
            if (!YenilenebilirMi) return false;

            string korunan = null;
            for (int i = 0; i < SunulanKartlar.Count; i++)
            {
                if (SunulanKartlar[i].Dal != SabitDal) continue;
                if (korunan == null || SunulanKartlar[i].Id == SabitKartId) korunan = SunulanKartlar[i].Id;
            }
            var onceki = new List<string>(SunulanKartlar.Count);
            for (int i = 0; i < SunulanKartlar.Count; i++)
                if (SunulanKartlar[i].Id != korunan) onceki.Add(SunulanKartlar[i].Id);

            KalanYenileme--;
            // İlk teklif sabittir; yenileme her zaman kural tabanlı teklif üretir.
            KuralTeklifiDoldur(onceki, !YanSilahSecimiAktif && _kartTeklifSayisi == 2, korunan);
            return true;
        }

        // Sıra: plan (sabit yol, yoksa aktif dal) > M1 garantisi > kurtarma > savunma ihtiyacı >
        // birleşimi açan > farklı dal > destek > kalanlar. Teklifte aynı kart iki kez olmaz.
        private void KuralTeklifiDoldur(List<string> kacinilan, bool m1Garantisi, string korunan)
        {
            SunulanKartlar.Clear();
            _kurtarmaKartId = null;

            var aday = new List<string>(TumKartlar.Length);
            for (int i = 0; i < TumKartlar.Length; i++)
            {
                if (YasalMi(TumKartlar[i].Id)) aday.Add(TumKartlar[i].Id);
            }
            for (int i = aday.Count - 1; i > 0; i--)
            {
                _kartRng ^= _kartRng << 13;
                _kartRng ^= _kartRng >> 17;
                _kartRng ^= _kartRng << 5;
                int j = (int)(_kartRng % (uint)(i + 1));
                string gecici = aday[i]; aday[i] = aday[j]; aday[j] = gecici;
            }
            // Yenilemede ekrandaki kartlar sona itilir.
            var ertelenen = new List<string>(3);
            if (kacinilan != null)
            {
                ertelenen.AddRange(aday.FindAll(kacinilan.Contains));
                aday.RemoveAll(kacinilan.Contains);
            }

            if (korunan != null) TeklifeEkle(korunan);
            else PlanKartiEkle(aday);

            if (m1Garantisi) TeklifeEkle("M1");

            if (_secimSirasi.Count >= KurtarmaSecimEsigi && AnaDal == null)
            {
                string kurtarma = KurtarmaKarti(aday);
                if (kurtarma != null && !DalTeklifteMi(kurtarma))
                {
                    TeklifeEkle(kurtarma);
                    _kurtarmaKartId = kurtarma;
                }
            }

            if (OyuncuCan < OyuncuMaxCan * IhtiyacCanOrani)
            {
                if (aday.Contains("K1")) TeklifeEkle("K1");
                else if (aday.Contains("K2")) TeklifeEkle("K2");
            }

            // Her evrim için tek açıcı: üç yer de aynı yola gitmez.
            for (int i = 0; i < aday.Count; i++)
            {
                string ipucu = EvrimIpucu(aday[i]);
                if (ipucu != null && !SunulanKartlar.Exists(k => EvrimIpucu(k.Id) == ipucu)) TeklifeEkle(aday[i]);
            }
            // Alternatif: başka bir dalın girişi veya ikinci basamağı.
            for (int i = 0; i < aday.Count && SunulanKartlar.Count < 2; i++)
            {
                if (!DalTeklifteMi(aday[i])) TeklifeEkle(aday[i]);
            }
            // İhtiyaç: can yerindeyse önce eksik destek, sonra farklı davranış veren kart.
            if (!PirpirAktif && aday.Contains("P1")) TeklifeEkle("P1");
            for (int i = 0; i < aday.Count; i++)
            {
                if (!DalTeklifteMi(aday[i])) TeklifeEkle(aday[i]);
            }
            for (int i = 0; i < aday.Count; i++) TeklifeEkle(aday[i]);
            for (int i = 0; i < ertelenen.Count; i++) TeklifeEkle(ertelenen[i]);
        }

        private void PlanKartiEkle(List<string> aday)
        {
            if (SabitKartId != null)
            {
                string sabit = aday.Contains(SabitKartId) ? SabitKartId : DalinKarti(aday, SabitDal);
                if (sabit != null) { TeklifeEkle(sabit); return; }
            }

            // Aktif dal: en çok kartı olan ve hâlâ kartı kalan; eşitlikte önce başlanan.
            string enIyi = null;
            int enCok = 0;
            for (int i = 0; i < _secimSirasi.Count; i++)
            {
                string dal = _secimSirasi[i].Substring(0, 1);
                int adet = DalSeviyesi(dal);
                if (adet <= enCok) continue;
                string kart = DalinKarti(aday, dal);
                if (kart == null) continue;
                enCok = adet;
                enIyi = kart;
            }
            if (enIyi != null) TeklifeEkle(enIyi);
        }

        // En ilerideki evrim dalının kartı; eşitlikte önce başlanan, hiç başlanmadıysa Hilal yolu.
        private string KurtarmaKarti(List<string> aday)
        {
            string enIyi = null;
            int enCok = -1, enErken = int.MaxValue;
            for (int i = 0; i < EvrimDallari.Length; i++)
            {
                string kart = DalinKarti(aday, EvrimDallari[i]);
                if (kart == null) continue;
                int adet = DalSeviyesi(EvrimDallari[i]);
                int ilk = _secimSirasi.FindIndex(id => id.Substring(0, 1) == EvrimDallari[i]);
                if (ilk < 0) ilk = int.MaxValue;
                if (adet < enCok || (adet == enCok && ilk >= enErken)) continue;
                enCok = adet; enErken = ilk; enIyi = kart;
            }
            return enIyi;
        }

        // Dalın kartlarından evrim açan varsa o, yoksa karışık sıradaki ilki.
        private string DalinKarti(List<string> aday, string dal)
        {
            string ilk = null;
            for (int i = 0; i < aday.Count; i++)
            {
                if (aday[i].Substring(0, 1) != dal) continue;
                if (EvrimIpucu(aday[i]) != null) return aday[i];
                if (ilk == null) ilk = aday[i];
            }
            return ilk;
        }

        private bool TeklifteMi(string kartId)
        {
            for (int i = 0; i < SunulanKartlar.Count; i++)
                if (SunulanKartlar[i].Id == kartId) return true;
            return false;
        }

        private bool DalTeklifteMi(string kartId)
        {
            for (int i = 0; i < SunulanKartlar.Count; i++)
                if (SunulanKartlar[i].Dal[0] == kartId[0]) return true;
            return false;
        }
    }
}

namespace Glowbite.Simulasyon
{
    public enum MerkezModu
    {
        Dinamik = 0,
        SolEl = 1,
        SagEl = 2,
        Sabit = 3
    }

    public readonly struct HareketNiyeti
    {
        public readonly SimVektor2 Yon;
        public readonly float Buyukluk;
        public readonly bool Surukleniyor;
        public readonly bool KisaDokunmaOldu;
        public readonly SimVektor2 KisaDokunmaKonumPx;
        public readonly SimVektor2 MerkezPx;
        public readonly SimVektor2 ParmakPx;
        public readonly float DpOlcegi;

        public static readonly HareketNiyeti Bos = new HareketNiyeti(
            SimVektor2.Sifir,
            0f,
            false,
            false,
            SimVektor2.Sifir,
            SimVektor2.Sifir,
            SimVektor2.Sifir,
            1f);

        public HareketNiyeti(
            SimVektor2 yon,
            float buyukluk,
            bool surukleniyor,
            bool kisaDokunmaOldu,
            SimVektor2 kisaDokunmaKonumPx,
            SimVektor2 merkezPx,
            SimVektor2 parmakPx,
            float dpOlcegi)
        {
            Yon = yon;
            Buyukluk = buyukluk;
            Surukleniyor = surukleniyor;
            KisaDokunmaOldu = kisaDokunmaOldu;
            KisaDokunmaKonumPx = kisaDokunmaKonumPx;
            MerkezPx = merkezPx;
            ParmakPx = parmakPx;
            DpOlcegi = dpOlcegi;
        }

        /// <summary>Ekran yönünü, Y ekseninde <paramref name="derece"/> dönük kameranın dünya yönüne çevirir.</summary>
        public HareketNiyeti Dondur(float derece)
        {
            double r = derece * System.Math.PI / 180.0;
            float cos = (float)System.Math.Cos(r);
            float sin = (float)System.Math.Sin(r);
            var yon = new SimVektor2(Yon.X * cos + Yon.Y * sin, -Yon.X * sin + Yon.Y * cos);
            return new HareketNiyeti(yon, Buyukluk, Surukleniyor, KisaDokunmaOldu, KisaDokunmaKonumPx, MerkezPx, ParmakPx, DpOlcegi);
        }
    }

    public sealed class TekParmakNiyet
    {
        private readonly SavasSabitleri _sabitler;

        private int? _aktifParmakId;
        private SimVektor2 _merkezPx;
        private SimVektor2 _parmakPx;
        private float _baslangicSuresi;
        private float _enBuyukMesafeDp;
        private float _dpi;
        private bool _kisaDokunmaBekliyor;
        private SimVektor2 _kisaDokunmaKonumPx;

        public MerkezModu Mod { get; set; } = MerkezModu.Dinamik;
        public SimVektor2 SabitMerkezPx { get; set; }
        public int? AktifParmakId => _aktifParmakId;
        public bool Basili => _aktifParmakId.HasValue;

        public TekParmakNiyet(SavasSabitleri sabitler = null)
        {
            _sabitler = sabitler ?? SavasSabitleri.Varsayilan();
            _dpi = 160f;
        }

        private float PxPerDp(float dpi)
        {
            float etkinDpi = dpi <= 0f ? 160f : dpi;
            return etkinDpi / 160f;
        }

        public void Basla(int parmakId, SimVektor2 konumPx, float simdiSaniye, float dpi)
        {
            if (_aktifParmakId.HasValue && _aktifParmakId.Value != parmakId)
            {
                return;
            }

            _aktifParmakId = parmakId;
            _dpi = dpi <= 0f ? 160f : dpi;
            _parmakPx = konumPx;
            _merkezPx = Mod == MerkezModu.Sabit ? SabitMerkezPx : konumPx;
            _baslangicSuresi = simdiSaniye;
            _enBuyukMesafeDp = 0f;
        }

        public void Tasi(int parmakId, SimVektor2 konumPx, float dpi)
        {
            if (!_aktifParmakId.HasValue || _aktifParmakId.Value != parmakId)
            {
                return;
            }

            _dpi = dpi <= 0f ? 160f : dpi;
            _parmakPx = konumPx;

            float pxPerDp = PxPerDp(_dpi);
            SimVektor2 farkPx = _parmakPx - _merkezPx;
            float mesafeDp = farkPx.Uzunluk / pxPerDp;

            if (mesafeDp > _enBuyukMesafeDp)
            {
                _enBuyukMesafeDp = mesafeDp;
            }

            if (Mod == MerkezModu.Dinamik && mesafeDp > _sabitler.TamHizDp)
            {
                SimVektor2 yon = farkPx.Normalize();
                float maxPx = _sabitler.TamHizDp * pxPerDp;
                _merkezPx = _parmakPx - yon * maxPx;
            }
        }

        public void Bitir(int parmakId, SimVektor2 konumPx, float simdiSaniye, float dpi)
        {
            if (!_aktifParmakId.HasValue || _aktifParmakId.Value != parmakId)
            {
                return;
            }

            Tasi(parmakId, konumPx, dpi);

            float sure = simdiSaniye - _baslangicSuresi;
            if (sure < _sabitler.KisaDokunmaSuresi && _enBuyukMesafeDp < _sabitler.OluAlanDp)
            {
                _kisaDokunmaBekliyor = true;
                _kisaDokunmaKonumPx = konumPx;
            }

            _aktifParmakId = null;
            _merkezPx = SimVektor2.Sifir;
            _parmakPx = SimVektor2.Sifir;
            _enBuyukMesafeDp = 0f;
        }

        public void Iptal()
        {
            _aktifParmakId = null;
            _merkezPx = SimVektor2.Sifir;
            _parmakPx = SimVektor2.Sifir;
            _enBuyukMesafeDp = 0f;
            _kisaDokunmaBekliyor = false;
        }

        public HareketNiyeti NiyetiTuket()
        {
            bool kisaDokunma = _kisaDokunmaBekliyor;
            SimVektor2 kisaKonum = _kisaDokunmaKonumPx;
            _kisaDokunmaBekliyor = false;

            float pxPerDp = PxPerDp(_dpi);
            if (!_aktifParmakId.HasValue)
            {
                return new HareketNiyeti(
                    SimVektor2.Sifir,
                    0f,
                    false,
                    kisaDokunma,
                    kisaKonum,
                    SimVektor2.Sifir,
                    SimVektor2.Sifir,
                    pxPerDp);
            }

            SimVektor2 farkPx = _parmakPx - _merkezPx;
            float mesafeDp = farkPx.Uzunluk / pxPerDp;

            if (mesafeDp <= _sabitler.OluAlanDp)
            {
                return new HareketNiyeti(
                    SimVektor2.Sifir,
                    0f,
                    true,
                    kisaDokunma,
                    kisaKonum,
                    _merkezPx,
                    _parmakPx,
                    pxPerDp);
            }

            float aralik = _sabitler.TamHizDp - _sabitler.OluAlanDp;
            float buyukluk = aralik <= 1e-5f ? 1f : (mesafeDp - _sabitler.OluAlanDp) / aralik;
            if (buyukluk > 1f)
            {
                buyukluk = 1f;
            }
            if (buyukluk < 0f)
            {
                buyukluk = 0f;
            }

            return new HareketNiyeti(
                farkPx.Normalize(),
                buyukluk,
                true,
                kisaDokunma,
                kisaKonum,
                _merkezPx,
                _parmakPx,
                pxPerDp);
        }
    }
}


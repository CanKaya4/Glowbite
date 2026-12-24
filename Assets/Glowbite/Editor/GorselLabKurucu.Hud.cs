using System;
using System.IO;
using System.Linq;
using Glowbite.Editor;
using Glowbite.Sunum;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Glowbite.EditorAraclari
{
    // İnce cam HUD, yalın kart ekranı ve jeneratör çekirdeği bağları (menü 23). Yalnız OrmanGecidi_Savas sahnesine yazar;
    // kayıtlı nesneleri yerinde yeniden biçimler, böylece oyun denetleyicisinin bağları korunur.
    public static partial class GorselLabKurucu
    {
        private const string HudKlasor = OrmanKok + "Textures/Hud/";
        private static readonly Vector2 Orta = new Vector2(0.5f, 0.5f), SolOrta = new Vector2(0f, 0.5f), SolUst = new Vector2(0f, 1f);

        [MenuItem("Glowbite/OrmanGecidi/23 Ince HUD, kart ekrani ve his baglarini kur")]
        public static void HudKur()
        {
            var oyun = Tek<Savas3DOyunKontrolcu>();
            if (oyun == null || !oyun.gameObject.scene.path.EndsWith("OrmanGecidi_Savas.unity")) throw new InvalidOperationException("OrmanGecidi_Savas acik olmali");
            Directory.CreateDirectory(HudKlasor);
            var so = new SerializedObject(oyun);
            T Bag<T>(string alan) where T : Object => so.FindProperty(alan).objectReferenceValue as T ?? throw new InvalidOperationException(alan + " bagli degil");
            Transform hud = Bag<GameObject>("hudKatmanKok").transform;
            UstHud(oyun, hud, Bag<TMP_Text>("seviyeYazi"));
            KartEkrani(Bag<KartSecimGorunumu>("kartGorunumu"));
            CekirdekKur();
            Scene sahne = oyun.gameObject.scene;
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Rapor("ORMAN hud: ince cam HUD ve yalin kart ekrani baglandi");
        }

        // ---------------------------------------------------------------- Üst HUD

        private static void UstHud(Savas3DOyunKontrolcu oyun, Transform hud, TMP_Text seviye)
        {
            Sprite cam = HudCiz("HudCam", 96, 96, 36, p => CamPanel(p, 96f, 96f, 26f, 0.66f, 2f, 0.85f));
            Sprite hap = HudCiz("HudHap", 64, 48, 0, p => CamPanel(p, 64f, 48f, 23f, 0.66f, 2f, 0.80f), new Vector4(27f, 0f, 27f, 0f));
            Sprite daire = HudCiz("HudDaire", 96, 96, 0, p => CamPanel(p, 96f, 96f, 47f, 0.66f, 2.2f, 0.85f));
            Sprite halka = HudCiz("HudAmblemHalka", 104, 104, 0, p => CamPanel(p, 104f, 104f, 51f, 0.92f, 3f, 1f));
            Sprite canKanal = HudCiz("CanKanal", 246, 24, 0, p => ArayuzV3.Katman(Color.clear, Saydam("#080D12", 0.88f), ArayuzV3.Kutucuk(p, new Vector2(123f, 12f), new Vector2(122.5f, 11.5f), 8f)));
            Sprite canDolgu = HudCiz("CanDolgu", 240, 18, 0, p =>
            {
                float isik = Mathf.Lerp(0.74f, 1f, Mathf.SmoothStep(0f, 1f, p.y / 18f));
                return ArayuzV3.Katman(Color.clear, new Color(isik, isik, isik, 1f), ArayuzV3.Kutucuk(p, new Vector2(120f, 9f), new Vector2(119.5f, 8.5f), 6f));
            });
            Sprite ince = HudCiz("InceCubuk", 216, 8, 0, p => ArayuzV3.Katman(Color.clear, Color.white, ArayuzV3.Kutucuk(p, new Vector2(108f, 4f), new Vector2(107.5f, 3.5f), 3.5f)));
            Sprite xp = HudCiz("XpSerit", 256, 4, 0, p => Color.Lerp(ArayuzV3.Hex("#FFC247"), ArayuzV3.Hex("#6FEBCB"), Mathf.SmoothStep(0f, 1f, p.x / 256f)));
            Sprite dugum = HudCiz("DugumBos", 32, 32, 0, p =>
            {
                Color c = ArayuzV3.Katman(Color.clear, Saydam("#D3A65A", 0.72f), ArayuzV3.Daire(p, 16f, 16f, 14f));
                return ArayuzV3.Daire(p, 16f, 16f, 11.6f) < 0f ? Saydam("#0A1016", 0.90f) : c;
            });
            Sprite nokta = HudCiz("Nokta", 32, 32, 0, p => ArayuzV3.Katman(Color.clear, Color.white, ArayuzV3.Daire(p, 16f, 16f, 14.5f)));
            Sprite isik = YumusakIsik();

            RectTransform serit = HudBul(hud, "UstSavasSeridi");
            serit.GetComponent<Image>().enabled = false;
            serit.sizeDelta = new Vector2(serit.sizeDelta.x, 160f);
            foreach (string ad in new[] { "AltCizgi", "CanIkon", "AyracSol", "AyracSag" }) HudBul(serit, ad).gameObject.SetActive(false);

            // Sol: sınıf amblemi, can çubuğu, altında ritim noktaları ve can sayısı.
            Resim(serit, "SolCam", cam, Color.white, SolOrta, SolOrta, new Vector2(24f, 0f), new Vector2(372f, 112f)).transform.SetSiblingIndex(0);
            HudKoy(HudBul(serit, "AvatarKok"), SolOrta, Orta, new Vector2(80f, 0f), new Vector2(88f, 88f));
            HudBul(serit, "AvatarKok/AvatarHalka").GetComponent<Image>().sprite = halka;
            HudBul(serit, "AvatarKok/Avatar").sizeDelta = new Vector2(-14f, -14f);
            RectTransform can = HudBul(serit, "CanBarKok");
            HudKoy(can, SolOrta, SolOrta, new Vector2(134f, 20f), new Vector2(246f, 24f));
            Image kanal = HudBul(can, "CanKanal").GetComponent<Image>(), dolgu = HudBul(can, "CanDolgu").GetComponent<Image>();
            kanal.sprite = canKanal;
            kanal.type = Image.Type.Simple;
            Image iz = Resim(can, "CanIz", canDolgu, Color.white, Orta, Orta, Vector2.zero, new Vector2(240f, 18f));
            Yatay(iz);
            iz.transform.SetSiblingIndex(kanal.transform.GetSiblingIndex() + 1);
            dolgu.sprite = canDolgu;
            Yatay(dolgu);
            RectTransform canYazi = HudBul(can, "CanYazi");
            HudKoy(canYazi, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0f, -41f), new Vector2(138f, 36f));
            Yazila(canYazi, 27f, TextAlignmentOptions.MidlineRight);

            var dugumler = new RectTransform[4];
            var dolgular = new Image[4];
            var isiklar = new Image[4];
            for (int i = 0; i < 4; i++)
            {
                Image kok = Resim(can, "Ritim" + i, dugum, Color.white, SolOrta, Orta, new Vector2(12f + i * 29f, -41f), new Vector2(24f, 24f));
                isiklar[i] = Resim(kok.transform, "Isik", isik, Color.clear, Orta, Orta, Vector2.zero, new Vector2(46f, 46f));
                dolgular[i] = Resim(kok.transform, "Dolgu", nokta, Color.clear, Orta, Orta, Vector2.zero, new Vector2(16f, 16f));
                dugumler[i] = kok.rectTransform;
            }

            // Orta: tek satır durum ve ince çubuk.
            RectTransform orta = HudBul(serit, "DalgaKok");
            HudKoy(orta, Orta, Orta, Vector2.zero, new Vector2(264f, 88f));
            Resim(orta, "OrtaCam", cam, Color.white, Orta, Orta, Vector2.zero, new Vector2(264f, 88f)).transform.SetSiblingIndex(0);
            RectTransform yol = HudBul(orta, "DalgaYazi"), bar = HudBul(orta, "DalgaBarKok");
            HudKoy(yol, Orta, Orta, new Vector2(0f, 10f), new Vector2(236f, 46f));
            Yazila(yol, 31f, TextAlignmentOptions.Center);
            HudKoy(bar, new Vector2(0.5f, 0f), Orta, new Vector2(0f, 21f), new Vector2(216f, 8f));
            Image yolKanal = HudBul(bar, "DalgaKanal").GetComponent<Image>(), yolDolgu = HudBul(bar, "DalgaIlerlemeDolgu").GetComponent<Image>();
            yolKanal.sprite = yolDolgu.sprite = ince;
            yolKanal.type = Image.Type.Simple;
            yolKanal.color = Saydam("#080D12", 0.85f);
            yolDolgu.rectTransform.sizeDelta = Vector2.zero;
            Yatay(yolDolgu);

            // Sağ: 144 birimlik dokunma alanı durur, görünen daire küçülür.
            RectTransform dur = HudBul(serit, "DuraklatButon");
            HudKoy(dur, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(144f, 144f));
            Resim(dur, "Cam", daire, Color.white, Orta, Orta, new Vector2(4f, 0f), new Vector2(88f, 88f)).transform.SetSiblingIndex(0);
            HudKoy(HudBul(dur, "Ikon"), Orta, Orta, new Vector2(4f, 0f), new Vector2(38f, 38f));

            RectTransform boss = HudBul(hud, "BossPanel");
            boss.anchoredPosition = new Vector2(0f, -164f);
            Image bossZemin = HudBul(boss, "BossZemin").GetComponent<Image>();
            bossZemin.sprite = cam;
            bossZemin.type = Image.Type.Sliced;
            bossZemin.color = Color.white;

            // Alt: ekranın dibine oturan şerit; seviye yazısı ayrı rozette, güvenli alanda.
            RectTransform alt = HudBul(hud, "XpAltSerit");
            alt.anchorMin = Vector2.zero;
            alt.anchorMax = new Vector2(1f, 0f);
            alt.pivot = new Vector2(0.5f, 0f);
            alt.offsetMin = Vector2.zero;
            alt.offsetMax = new Vector2(0f, 10f);
            HudBul(alt, "DeneyimIkon").gameObject.SetActive(false);
            RectTransform xpKok = HudBul(alt, "XpBarKok");
            Doldur(xpKok);
            Image xpKanal = HudBul(xpKok, "XpKanal").GetComponent<Image>(), xpDolgu = HudBul(xpKok, "XpDolgu").GetComponent<Image>();
            Doldur(xpKanal.rectTransform);
            Doldur(xpDolgu.rectTransform);
            xpKanal.sprite = null;
            xpKanal.type = Image.Type.Simple;
            xpKanal.color = Saydam("#080D12", 0.78f);
            xpDolgu.sprite = xp;
            xpDolgu.color = Color.white;
            Yatay(xpDolgu);
            Image uc = Resim(xpKok, "XpUc", isik, new Color(1f, 0.98f, 0.90f, 0.95f), Orta, Orta, Vector2.zero, new Vector2(34f, 12f));

            // Yeniden kurulumda yazı eski rozetin içindedir; rozet silinmeden dışarı alınır.
            seviye.transform.SetParent(hud, false);
            Image rozet = Resim(hud, "SeviyeRozet", hap, Color.white, Vector2.zero, Vector2.zero, new Vector2(24f, 26f), new Vector2(116f, 48f));
            rozet.transform.SetSiblingIndex(alt.GetSiblingIndex() + 1);
            seviye.transform.SetParent(rozet.transform, false);
            HudKoy(seviye.rectTransform, Orta, Orta, Vector2.zero, new Vector2(100f, 42f));
            Yazila(seviye.rectTransform, 28f, TextAlignmentOptions.Center);

            var g = hud.GetComponent<SavasHudGorunumu>();
            if (g == null) g = hud.gameObject.AddComponent<SavasHudGorunumu>();
            Yaz(g, ("canDolgu", dolgu), ("canIz", iz), ("dugumler", dugumler), ("dugumDolgu", dolgular), ("dugumIsik", isiklar),
                ("yolDolgu", yolDolgu), ("yolYazi", yol.GetComponent<TMP_Text>()), ("xpSerit", alt), ("xpDolgu", xpDolgu), ("xpUc", uc.rectTransform),
                ("guvenliAlan", hud.parent));
            Yaz(oyun, ("hud", g));
        }

        // ---------------------------------------------------------------- Kart ekranı

        private static void KartEkrani(KartSecimGorunumu gorunum)
        {
            string hatali = KartMetni.Uyusmayan();
            if (hatali != null) throw new InvalidOperationException("Kart kisa metni kuralla uyusmuyor: " + hatali);
            Sprite zemin = HudCiz("KartCam", 192, 192, 72, p => Obsidyen(p, 192f, false));
            Sprite altin = HudCiz("KartCamEvrim", 192, 192, 72, p => Obsidyen(p, 192f, true));
            Sprite maske = HudCiz("KartMaske", 96, 96, 40, p => ArayuzV3.Katman(Color.clear, Color.white, Pahli(p, 48f, 47f, KartPah)));
            Sprite madalyon = HudCiz("KartMadalyon", 256, 256, 0, Madalyon);
            // Evrim satırı: kartla aynı kesik köşeli, içi sıcak koyu pirinç plaka.
            Sprite plaka = HudCiz("KartPlaka", 64, 64, 24, p =>
            {
                float d = Pahli(p, 32f, 31f, 11f);
                Color c = Color.Lerp(ArayuzV3.Hex("#3A2510"), ArayuzV3.Hex("#6E481C"), p.y / 64f);
                c = Color.Lerp(c, Pirinc_(p, 64f, 2f), Mathf.Clamp01(1.9f - Mathf.Abs(d + 2f)));
                c.a = Mathf.Clamp01(0.5f - d);
                return c;
            });
            Sprite raptiye = HudCiz("KartRaptiye", 96, 96, 0, Raptiye);
            // Kartın dışına taşan ışık: kenarda ince parlak çizgi, dışa doğru yumuşak sönüş.
            Sprite tasma = HudCiz("KartIsik", 224, 224, 90, p =>
            {
                float d = Pahli(p, 112f, 72f, KartPah);
                float a = d > 0f ? 0.80f * Mathf.Exp(-d * d / 230f) * Mathf.Clamp01((39f - d) / 10f) : Mathf.Exp(d / 2.2f);
                return new Color(1f, 1f, 1f, Mathf.Clamp01(a));
            });
            var nokta = AssetDatabase.LoadAssetAtPath<Sprite>(HudKlasor + "UI_Nokta.png");

            Transform kok = gorunum.transform;
            HudBul(kok, "Karartma").GetComponent<Image>().color = Saydam("#07090C", 0.90f);
            RectTransform ic = HudBul(kok, "Icerik");
            RectTransform elmas = HudBul(ic, "Elmas"), baslik = HudBul(ic, "SeviyeBaslik"), altBaslik = HudBul(ic, "AltBaslik");
            HudKoy(elmas, SolUst, Orta, new Vector2(540f, -238f), new Vector2(40f, 48f));
            elmas.GetComponent<Image>().color = ArayuzV3.Hex("#E3B25C");
            HudKoy(baslik, SolUst, Orta, new Vector2(540f, -322f), new Vector2(1000f, 110f));
            Yazila(baslik, 88f, TextAlignmentOptions.Center, 3f);
            HudKoy(altBaslik, SolUst, Orta, new Vector2(540f, -410f), new Vector2(400f, 54f));
            Yazila(altBaslik, 38f, TextAlignmentOptions.Center, 2f);
            altBaslik.GetComponent<TMP_Text>().color = Saydam("#FCE7BE", 0.80f);
            foreach ((string ad, float x) in new[] { ("CizgiSol", 310f), ("CizgiSag", 770f) })
            {
                RectTransform c = HudBul(ic, ad);
                HudKoy(c, SolUst, Orta, new Vector2(x, -411f), new Vector2(120f, 2f));
                c.GetComponent<Image>().color = Saydam("#E3B25C", 0.70f);
            }

            var so = new SerializedObject(gorunum);
            so.FindProperty("normalZemin").objectReferenceValue = zemin;
            so.FindProperty("altinZemin").objectReferenceValue = altin;
            so.FindProperty("kartMaskesi").objectReferenceValue = maske;
            so.FindProperty("pinSimgesi").objectReferenceValue = raptiye;
            SerializedProperty dal = so.FindProperty("dalIkonlari"), oyma = so.FindProperty("oymaIkonlari");
            Sprite fenerIkon = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Glowbite/Art/UI/ArayuzV3/UI_V3_YanFener.png");
            if (fenerIkon != null)
            {
                if (dal.arraySize < 7) dal.arraySize = 7;
                dal.GetArrayElementAtIndex(6).objectReferenceValue = fenerIkon;
            }
            const string atesYol = "Assets/Glowbite/Art/UI/ArayuzV3/UI_V3_Ates.png";
            Sprite atesIkon = AssetDatabase.LoadAssetAtPath<Sprite>(atesYol);
            if (atesIkon == null)
            {
                Texture2D t = ArayuzV3.Ciz(128, 128, ArayuzV3.AtesIkonu);
                File.WriteAllBytes(atesYol, t.EncodeToPNG());
                Object.DestroyImmediate(t);
                AssetDatabase.ImportAsset(atesYol, ImportAssetOptions.ForceUpdate);
                var ti = (TextureImporter)AssetImporter.GetAtPath(atesYol);
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.npotScale = TextureImporterNPOTScale.None;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
                atesIkon = AssetDatabase.LoadAssetAtPath<Sprite>(atesYol);
            }
            if (atesIkon != null)
            {
                if (dal.arraySize < 8) dal.arraySize = 8;
                dal.GetArrayElementAtIndex(7).objectReferenceValue = atesIkon;
            }
            oyma.arraySize = dal.arraySize;
            for (int i = 0; i < dal.arraySize; i++)
            {
                Sprite kaynak = (Sprite)dal.GetArrayElementAtIndex(i).objectReferenceValue;
                oyma.GetArrayElementAtIndex(i).objectReferenceValue = kaynak != null ? Oyma(kaynak) : null;
            }
            SerializedProperty ekler = so.FindProperty("ekler");
            ekler.arraySize = 3;
            const float Sol = 296f, En = 648f, OrtaX = Sol + En * 0.5f;
            for (int i = 0; i < 3; i++)
            {
                RectTransform kart = HudBul(ic, "Kart_" + i);
                var z = kart.GetComponent<Image>();
                z.sprite = zemin;
                z.type = Image.Type.Sliced;
                Image isik = Resim(kart, "SecimIsigi", tasma, Color.clear, Orta, Orta, Vector2.zero, kart.sizeDelta + new Vector2(80f, 80f));
                isik.transform.SetSiblingIndex(0);
                Transform eskiSerit = kart.Find("TurSeridi");
                if (eskiSerit != null) Object.DestroyImmediate(eskiSerit.gameObject);
                HudBul(kart, "Ayrac").gameObject.SetActive(false);
                HudBul(kart, "IkonParilti").gameObject.SetActive(false);
                RectTransform kutu = HudBul(kart, "IkonKutusu"), simge = HudBul(kart, "IkonKutusu/Ikon");
                HudKoy(kutu, SolUst, Orta, new Vector2(160f, -166f), new Vector2(222f, 222f));
                var madalya = kutu.GetComponent<Image>();
                madalya.sprite = madalyon;
                madalya.type = Image.Type.Simple;
                madalya.color = Color.white;
                simge.sizeDelta = new Vector2(-112f, -112f);
                simge.GetComponent<Image>().color = Color.white;
                // Oyma: simgenin altında koyu, üstünde ışık alan ince kenar.
                foreach (Shadow eskiGolge in simge.GetComponents<Shadow>()) Object.DestroyImmediate(eskiGolge);
                foreach ((string renk, float a, float dy) in new[] { ("#000000", 0.75f, -4f), ("#FFF0C8", 0.30f, 2f) })
                {
                    var g = simge.gameObject.AddComponent<Shadow>();
                    g.effectColor = Saydam(renk, a);
                    g.effectDistance = new Vector2(0f, dy);
                }

                RectTransform tur = HudBul(kart, "DalSeviye"), ad = HudBul(kart, "Baslik"), etki = HudBul(kart, "Etki"), evrim = HudBul(kart, "BirlesimEtiketi");
                HudKoy(tur, SolUst, Orta, new Vector2(OrtaX - 75f, -52f), new Vector2(En - 150f, 38f));
                Yazila(tur, 25f, TextAlignmentOptions.MidlineLeft, 6f);
                HudKoy(ad, SolUst, Orta, new Vector2(OrtaX, -112f), new Vector2(En, 70f));
                Yazila(ad, 56f, TextAlignmentOptions.MidlineLeft);
                HudKoy(etki, SolUst, Orta, new Vector2(OrtaX, -204f), new Vector2(En, 96f));
                var e = Yazila(etki, 40f, TextAlignmentOptions.TopLeft);
                e.textWrappingMode = TextWrappingModes.Normal;
                e.lineSpacing = 4f;
                e.richText = true;
                e.color = Saydam("#E9DCC3", 0.92f);
                HudKoy(evrim, SolUst, Orta, new Vector2(Sol + En - 222f, -288f), new Vector2(444f, 52f));
                HudKoy(HudBul(evrim, "Cekic"), SolUst, Orta, new Vector2(34f, -26f), new Vector2(38f, 38f));
                HudKoy(HudBul(evrim, "Metin"), SolUst, Orta, new Vector2(252f, -26f), new Vector2(366f, 44f));
                Yazila(HudBul(evrim, "Metin"), 28f, TextAlignmentOptions.MidlineLeft).color = ArayuzV3.Hex("#FFD688");
                var plakaResmi = evrim.GetComponent<Image>();
                plakaResmi.sprite = plaka;
                plakaResmi.type = Image.Type.Sliced;
                plakaResmi.color = Color.white;

                SerializedProperty ek = ekler.GetArrayElementAtIndex(i), noktalar = ek.FindPropertyRelative("noktalar");
                ek.FindPropertyRelative("isik").objectReferenceValue = isik;
                noktalar.arraySize = 5;
                for (int n = 0; n < 5; n++)
                    noktalar.GetArrayElementAtIndex(n).objectReferenceValue = Resim(kart, "Seviye" + n, nokta, Color.white, SolUst, Orta, new Vector2(Sol + 11f + n * 34f, -288f), new Vector2(20f, 20f));
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private const float KartPah = 24f;

        // Köşesi 45 derece kesik kare; negatif değer içeridedir.
        private static float Pahli(Vector2 p, float orta, float yari, float pah)
        {
            float x = Mathf.Abs(p.x - orta), y = Mathf.Abs(p.y - orta);
            return Mathf.Max(Mathf.Max(x, y) - yari, (x + y - (2f * yari - pah)) * 0.7071f);
        }

        // Antika pirinç: sol üstten ışık alır, sağ altta kararır.
        private static Color Pirinc_(Vector2 p, float boy, float guc)
        {
            float isik = Mathf.Clamp01(0.5f + (p.y - p.x) / boy * 0.75f);
            return Color.Lerp(ArayuzV3.Hex("#5A3F1C"), ArayuzV3.Hex(guc > 1f ? "#FFD07A" : "#D3A65C"), isik * isik * (3f - 2f * isik));
        }

        /// <summary>Kart zemini: arduvaz-obsidyen gövde, çift hatlı çentikli pirinç çerçeve, üst kenarda sıcak ışık. Dilimli çizilir.</summary>
        private static Color Obsidyen(Vector2 p, float boy, bool evrim)
        {
            float orta = boy * 0.5f, d = Pahli(p, orta, orta - 1f, KartPah), ust = boy - p.y;
            Color c = Color.Lerp(ArayuzV3.Hex("#0B0E12"), ArayuzV3.Hex(evrim ? "#241C14" : "#1B2026"), p.y / boy);
            c = Color.Lerp(c, ArayuzV3.Hex(evrim ? "#8A5A22" : "#5C4022"), (evrim ? 0.62f : 0.46f) * Mathf.Exp(-ust / 20f));
            // Taşın kırık kenarı: dış hattın hemen içinde koyu oluk.
            c = Color.Lerp(c, Color.black, 0.55f * Mathf.Clamp01(1f - Mathf.Abs(d + 8f) / 5f));
            Color pirinc = Pirinc_(p, boy, evrim ? 2f : 1f);
            c = Color.Lerp(c, pirinc, 0.55f * Mathf.Clamp01(1.3f - Mathf.Abs(d + 13f)));
            c = Color.Lerp(c, pirinc, Mathf.Clamp01((evrim ? 2.6f : 2.1f) - Mathf.Abs(d + 2.6f)));
            // Dört köşede çerçeveye gömülü küçük pul.
            float kx = orta - Mathf.Abs(p.x - orta), ky = orta - Mathf.Abs(p.y - orta), pul = Mathf.Abs(kx - 29f) + Mathf.Abs(ky - 29f) - 7f;
            c = Color.Lerp(c, Color.black, 0.8f * Mathf.Clamp01(0.5f - (pul - 2.5f)));
            c = Color.Lerp(c, pirinc, Mathf.Clamp01(0.5f - pul));
            c.a = Mathf.Clamp01(0.5f - d) * 0.985f;
            return c;
        }

        /// <summary>Bütün yolların ortak yuvası: çentikli kalın pirinç halka, iç oluk ve ortasında sıcak koyu taş.</summary>
        private static Color Madalyon(Vector2 p)
        {
            Vector2 m = p - new Vector2(128f, 128f);
            float r = m.magnitude, aci = Mathf.Atan2(m.y, m.x) / (Mathf.PI * 2f);
            Color c = Color.Lerp(ArayuzV3.Hex("#3A2814"), ArayuzV3.Hex("#0E1013"), Mathf.Clamp01(r / 92f));
            if (r > 92f)
            {
                // Halkanın kabartısı: dışa bakan yüz üstte aydınlık, içe bakan yüz altta aydınlık.
                float bombe = Mathf.Sin(Mathf.InverseLerp(92f, 122f, r) * Mathf.PI), isik = 0.5f + 0.5f * Vector2.Dot(m / r, new Vector2(-0.55f, 0.83f)) * (r > 107f ? 1f : -0.8f);
                c = Color.Lerp(ArayuzV3.Hex("#4A3216"), ArayuzV3.Hex("#E2B466"), Mathf.Clamp01(0.18f + 0.62f * isik * bombe + 0.12f * bombe));
                float centik = Mathf.Abs(Mathf.Repeat(aci * 24f, 1f) - 0.5f) * 2f;
                if (Mathf.Abs(r - 107f) < 8f) c = Color.Lerp(c, ArayuzV3.Hex("#2A1B0B"), 0.75f * Mathf.Clamp01((centik - 0.80f) * 9f));
            }
            c = Color.Lerp(c, Color.black, 0.8f * Mathf.Clamp01(1f - Mathf.Abs(r - 91f) / 3.2f));
            c = Color.Lerp(c, ArayuzV3.Hex("#B98A45"), 0.6f * Mathf.Clamp01(1.4f - Mathf.Abs(r - 84f)));
            c.a = Mathf.Clamp01(123f - r);
            return c;
        }

        /// <summary>Renkli yol ikonunu tek dilde pirinç kabartmaya çevirir: parlaklık tona, kenar eğimi ışığa döner.</summary>
        private static Sprite Oyma(Sprite kaynak)
        {
            var t = new Texture2D(2, 2);
            t.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(kaynak)));
            const int boy = 160;
            float Ton(float x, float y) { Color c = t.GetPixelBilinear(x / boy, y / boy); return c.a * (0.35f + 0.65f * c.grayscale); }
            Sprite s = HudCiz("Oyma_" + kaynak.name.Substring(kaynak.name.LastIndexOf('_') + 1), boy, boy, 0, p =>
            {
                Color c = t.GetPixelBilinear(p.x / boy, p.y / boy);
                float kabartma = Ton(p.x + 1.6f, p.y - 1.6f) - Ton(p.x - 1.6f, p.y + 1.6f);
                float isik = Mathf.Clamp01(Mathf.InverseLerp(0.12f, 0.78f, c.grayscale) * 0.75f + 0.12f + 0.12f * p.y / boy - kabartma * 0.9f);
                Color r = isik < 0.5f ? Color.Lerp(ArayuzV3.Hex("#4A2E10"), ArayuzV3.Hex("#C28A3C"), isik * 2f) : Color.Lerp(ArayuzV3.Hex("#C28A3C"), ArayuzV3.Hex("#FFE2A4"), isik * 2f - 1f);
                r.a = c.a;
                return r;
            });
            Object.DestroyImmediate(t);
            return s;
        }

        // Dik duran raptiye: başlık, boyun, tabla ve iğne. Boştaki eğimini kart ekranı verir.
        private static Color Raptiye(Vector2 p)
        {
            var o = new Vector2(48f, 0f);
            float bas = ArayuzV3.Kutucuk(p, o + Vector2.up * 82f, new Vector2(20f, 8f), 6f);
            float yari = Mathf.Lerp(18f, 11f, Mathf.Clamp01((p.y - 48f) / 28f)), boyun = Mathf.Max(Mathf.Abs(p.x - 48f) - yari, Mathf.Abs(p.y - 62f) - 15f);
            float tabla = ArayuzV3.Kutucuk(p, o + Vector2.up * 44f, new Vector2(27f, 6f), 5f);
            float igne = Mathf.Max(Mathf.Abs(p.x - 48f) - Mathf.Lerp(0.6f, 3.6f, Mathf.Clamp01((p.y - 6f) / 26f)), Mathf.Abs(p.y - 23f) - 17f);
            float a = Mathf.Clamp01(0.5f - Mathf.Min(Mathf.Min(bas, boyun), Mathf.Min(tabla, igne)));
            float ton = Mathf.Lerp(1f, 0.62f, Mathf.Clamp01((p.x - 40f) / 26f));
            return new Color(ton, ton, ton, a);
        }

        // ---------------------------------------------------------------- Jeneratör çekirdeği

        // Sahnedeki taşın kameraya bakmayan yüzleri atılmıştır; dönebilmesi için aynı biçim tam yüzlü ve kendi merkezinde kurulur.
        private static void CekirdekKur()
        {
            const string Ek = "Lab_JeneratorCekirdek", Canli = "CanliCekirdek";
            MeshRenderer[] hepsi = Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include);
            MeshRenderer[] eski = hepsi.Where(r => r.name.EndsWith(Ek)).OrderBy(r => r.bounds.center.z).ToArray();
            MeshRenderer[] cam = hepsi.Where(r => r.name.EndsWith("Lab_JeneratorCami")).OrderBy(r => r.bounds.center.z).ToArray();
            BolgeJeneratorGorunumu[] gorunum = Object.FindObjectsByType<BolgeJeneratorGorunumu>(FindObjectsInactive.Include)
                .OrderBy(g => new SerializedObject(g).FindProperty("sira").intValue).ToArray();
            if (eski.Length != gorunum.Length || cam.Length != gorunum.Length) throw new InvalidOperationException("Jenerator cekirdegi/cami eslesmedi");

            GorselLabMeshler kap = MeshKabiAc(OrmanKok + "Meshes/OrmanHis.asset");
            Color[] renk = eski[0].GetComponent<MeshFilter>().sharedMesh.colors;
            Mesh tas = TasMesh(renk.Length > 0 ? renk[0] : Color.white);
            AssetDatabase.AddObjectToAsset(tas, kap);
            EditorUtility.SetDirty(kap);
            AssetDatabase.SaveAssetIfDirty(kap);
            for (int i = 0; i < gorunum.Length; i++)
            {
                Transform ust = eski[i].transform.parent, onceki = ust.Find(Canli);
                if (onceki != null) Object.DestroyImmediate(onceki.gameObject);
                var go = new GameObject(Canli, typeof(MeshFilter), typeof(MeshRenderer)) { layer = eski[i].gameObject.layer };
                go.transform.SetParent(ust, false);
                go.transform.SetPositionAndRotation(eski[i].transform.TransformPoint(eski[i].GetComponent<MeshFilter>().sharedMesh.bounds.center), Quaternion.identity);
                go.GetComponent<MeshFilter>().sharedMesh = tas;
                var r = go.GetComponent<MeshRenderer>();
                r.sharedMaterial = eski[i].sharedMaterial;
                r.shadowCastingMode = eski[i].shadowCastingMode;
                r.receiveShadows = eski[i].receiveShadows;
                eski[i].enabled = false;
                Yaz(gorunum[i], ("canliCekirdek", r), ("camKafes", cam[i]));
            }
        }

        private static Mesh TasMesh(Color renk)
        {
            var v = new System.Collections.Generic.List<Vector3>();
            // İç içe iki sekiz yüzlü; ikincisi dönük durur, köşeleri birincinin yüzlerinden çıkar.
            foreach ((float r, float boy, float aci) in new[] { (0.34f, 0.52f, 21f), (0.29f, 0.40f, 66f) })
                for (int i = 0; i < 4; i++)
                {
                    Vector3 a = Quaternion.Euler(0f, aci + i * 90f, 0f) * Vector3.forward * r, b = Quaternion.Euler(0f, aci + i * 90f + 90f, 0f) * Vector3.forward * r;
                    v.Add(a); v.Add(b); v.Add(Vector3.up * boy);
                    v.Add(b); v.Add(a); v.Add(Vector3.down * boy);
                }
            Mesh m = YuzluMesh(v, Enumerable.Repeat(renk, v.Count).ToList());
            m.name = "CanliCekirdek";
            return m;
        }

        // ---------------------------------------------------------------- Yardımcılar

        private static Color Saydam(string hex, float a)
        {
            Color c = ArayuzV3.Hex(hex);
            c.a = a;
            return c;
        }

        /// <summary>Koyu arduvaz cam: yukarıdan aydınlanan gövde, sol üstte parlayan ince pirinç kenar.</summary>
        private static Color CamPanel(Vector2 p, float w, float h, float r, float saydam, float kenar, float kenarGuc, string ust = "#2A3844", string alt = "#121A21")
        {
            var m = new Vector2(w * 0.5f, h * 0.5f);
            float d = ArayuzV3.Kutucuk(p, m, m - Vector2.one * 0.5f, r), u = p.y / h;
            Color govde = Color.Lerp(ArayuzV3.Hex(alt), ArayuzV3.Hex(ust), u * u);
            // Üst iç kenarda cam kırılması.
            govde = Color.Lerp(govde, Color.white, 0.16f * Mathf.Clamp01(1f - Mathf.Abs(d + kenar + 1.6f) / 1.4f) * Mathf.Clamp01((u - 0.62f) / 0.3f));
            govde.a = saydam;
            float isik = Mathf.Clamp01(0.5f + 0.5f * ((p.y - m.y) / h - (p.x - m.x) / w) * 1.6f);
            Color pirinc = Color.Lerp(ArayuzV3.Hex("#8A6A38"), ArayuzV3.Hex("#F0CB84"), isik);
            pirinc.a = kenarGuc;
            Color c = Color.Lerp(govde, pirinc, Mathf.Clamp01(d + kenar + 0.5f) * kenarGuc);
            c.a = Mathf.Lerp(govde.a, 1f, Mathf.Clamp01(d + kenar + 0.5f) * kenarGuc) * Mathf.Clamp01(0.5f - d);
            return c;
        }

        private static Sprite YumusakIsik() => HudCiz("YumusakIsik", 64, 64, 0, p =>
        {
            float u = Mathf.Clamp01(1f - Vector2.Distance(p, new Vector2(32f, 32f)) / 31f);
            return new Color(1f, 1f, 1f, u * u * (3f - 2f * u));
        });

        private static Sprite HudCiz(string ad, int w, int h, float kenar, ArayuzV3.Boyayici boya, Vector4? sinir = null)
        {
            string yol = HudKlasor + "UI_" + ad + ".png";
            Texture2D doku = ArayuzV3.Ciz(w, h, boya);
            byte[] veri = doku.EncodeToPNG();
            Object.DestroyImmediate(doku);
            // Değişmeyen doku yeniden içe alınmaz.
            if (!File.Exists(yol) || !File.ReadAllBytes(yol).SequenceEqual(veri))
            {
                File.WriteAllBytes(yol, veri);
                AssetDatabase.ImportAsset(yol, ImportAssetOptions.ForceUpdate);
            }
            var ti = (TextureImporter)AssetImporter.GetAtPath(yol);
            Vector4 b = sinir ?? new Vector4(kenar, kenar, kenar, kenar);
            if (ti.textureType != TextureImporterType.Sprite || ti.spriteBorder != b || ti.mipmapEnabled)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.npotScale = TextureImporterNPOTScale.None;
                ti.spriteBorder = b;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
        }

        private static RectTransform HudBul(Transform kok, string yol) =>
            kok.Find(yol) as RectTransform ?? throw new InvalidOperationException(kok.name + "/" + yol + " yok");

        private static void HudKoy(RectTransform rt, Vector2 capa, Vector2 pivot, Vector2 konum, Vector2 boyut)
        {
            rt.anchorMin = rt.anchorMax = capa;
            rt.pivot = pivot;
            rt.anchoredPosition = konum;
            rt.sizeDelta = boyut;
        }

        private static void Doldur(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = Orta;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        private static void Yatay(Image i)
        {
            i.type = Image.Type.Filled;
            i.fillMethod = Image.FillMethod.Horizontal;
            i.fillOrigin = (int)Image.OriginHorizontal.Left;
        }

        /// <summary>Aynı adlı eski nesnenin yerine yeni görsel: menü ikinci kez çalışınca kopya oluşmaz.</summary>
        private static Image Resim(Transform ebeveyn, string ad, Sprite sprite, Color renk, Vector2 capa, Vector2 pivot, Vector2 konum, Vector2 boyut)
        {
            Transform eski = ebeveyn.Find(ad);
            if (eski != null) Object.DestroyImmediate(eski.gameObject);
            var go = new GameObject(ad, typeof(RectTransform), typeof(Image)) { layer = ebeveyn.gameObject.layer };
            var rt = (RectTransform)go.transform;
            rt.SetParent(ebeveyn, false);
            HudKoy(rt, capa, pivot, konum, boyut);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.type = sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            img.color = renk;
            img.raycastTarget = false;
            return img;
        }

        private static TMP_Text Yazila(RectTransform rt, float boyut, TextAlignmentOptions hiza, float aralik = 0f)
        {
            var t = rt.GetComponent<TMP_Text>();
            t.enableAutoSizing = true;
            t.fontSizeMin = boyut * 0.65f;
            t.fontSizeMax = t.fontSize = boyut;
            t.alignment = hiza;
            t.characterSpacing = aralik;
            return t;
        }
    }
}

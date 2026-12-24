using Glowbite.Simulasyon;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Glowbite.Editor
{
    /// <summary>
    /// Tur 7: bakır tel, alan efektleri, böcek ışıma maskesi, yuva ve özel ikonları tek adımda yeniler.
    /// Ayarlar kendi kurucularındadır (menü 12, 15, 16, 19); burada yalnız hedefli parçalar çağrılır.
    /// </summary>
    public static class Savas07TemizlikKurucu
    {
        private const string SahneYolu = "Assets/Glowbite/Scenes/CamSera_Savas.unity";

        [MenuItem("Glowbite/GorselV2/21 Gorsel Temizlik ve Ozel Ikonlar")]
        public static void Uygula()
        {
            var sahne = EditorSceneManager.GetActiveScene();
            var oyun = Object.FindAnyObjectByType<Savas3DOyunKontrolcu>(FindObjectsInactive.Include);
            var vfx = Object.FindAnyObjectByType<SavasVfxYoneticisi>(FindObjectsInactive.Include);
            var kart = Object.FindAnyObjectByType<KartSecimGorunumu>(FindObjectsInactive.Include);
            if (sahne.path != SahneYolu || oyun == null || vfx == null || kart == null) { Debug.LogError("TEMIZLIK_HATA: CamSera_Savas açık değil"); return; }

            Savas06CamSeraKurucu.BakirHatlariYenile(SektorHaritasi.FideTezgahi());
            var v = new SerializedObject(vfx);
            Savas06VfxKurucu.AlanEfektleri(v);
            v.ApplyModifiedPropertiesWithoutUndo();
            Savas06DusmanKurucu.MateryalleriYenile();
            Savas06DekorKurucu.SektorBagla(oyun);

            var o = new SerializedObject(oyun);
            o.FindProperty("skilButonu").objectReferenceValue = Savas06GeceKurucu.SkilButonuKur();
            o.ApplyModifiedPropertiesWithoutUndo();
            Savas06VfxKurucu.IkonBagla(new SerializedObject(kart));

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Debug.Log("TEMIZLIK_KURULDU");
        }
    }
}

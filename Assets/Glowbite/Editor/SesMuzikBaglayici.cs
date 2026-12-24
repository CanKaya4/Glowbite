using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Glowbite.EditorAraclari
{
    /// <summary>
    /// Assets/Glowbite/Ses/Muzik/ altındaki Kesif* ve Aksiyon* kliplerini aktif sahnedeki SeraSesKontrolcu yuvalarına bağlar.
    /// </summary>
    public static class SesMuzikBaglayici
    {
        private const string MuzikKlasoru = "Assets/Glowbite/Ses/Muzik";

        [MenuItem("Glowbite/Ses/Muzik Kliplerini Bagla")]
        public static void Bagla()
        {
            var ses = Object.FindAnyObjectByType<SeraSesKontrolcu>(FindObjectsInactive.Include);
            if (ses == null)
            {
                Debug.LogWarning("MUZIK: Aktif sahnede SeraSesKontrolcu bulunamadı.");
                return;
            }

            AudioClip kesif = KlipBul("Kesif");
            AudioClip aksiyon = KlipBul("Aksiyon");
            if (kesif == null && aksiyon == null)
            {
                Debug.Log($"MUZIK: {MuzikKlasoru} içinde 'Kesif*' veya 'Aksiyon*' klibi yok; yuvalar hazır bekliyor.");
                return;
            }

            var so = new SerializedObject(ses);
            so.FindProperty("kesifMuzik").objectReferenceValue = kesif;
            so.FindProperty("aksiyonMuzik").objectReferenceValue = aksiyon;
            so.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(ses.gameObject.scene);
            Debug.Log($"MUZIK_BAGLANDI: kesif={(kesif != null ? kesif.name : "bos")}, aksiyon={(aksiyon != null ? aksiyon.name : "bos")}");
        }

        private static AudioClip KlipBul(string onEk)
        {
            string[] guidler = AssetDatabase.FindAssets($"{onEk} t:AudioClip", new[] { MuzikKlasoru });
            if (guidler == null || guidler.Length == 0) return null;
            return AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guidler[0]));
        }
    }
}

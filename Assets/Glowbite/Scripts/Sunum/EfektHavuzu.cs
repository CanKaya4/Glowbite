using System.Collections.Generic;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Tek atımlık parçacık prefab'larının havuzu. Prefab başına kopya sınırı vardır; sınır dolunca en eski
    /// kopya yeniden oynar. Ömrü biten kopya kapanır, sahnede birikmez.
    /// </summary>
    public sealed class EfektHavuzu
    {
        private sealed class Kopya
        {
            public GameObject Go;
            public ParticleSystem Ps;
            public ParticleSystemRenderer Cizer;
            public float Biter;
        }

        private readonly Dictionary<GameObject, List<Kopya>> _havuz = new Dictionary<GameObject, List<Kopya>>(8);
        private readonly List<Kopya> _acik = new List<Kopya>(48);
        private readonly int _sinir;

        public EfektHavuzu(int prefabBasinaSinir) => _sinir = prefabBasinaSinir;

        /// <summary>Kök parçacığın rengi ve mesh'i istenirse ezilir; alt parçacıklar prefab'daki gibi kalır.</summary>
        public bool Oynat(GameObject prefab, Transform ebeveyn, Vector3 konum, Quaternion donus, float olcek, float omur, Color? renk = null, Mesh mesh = null)
        {
            if (prefab == null) return false;
            Kopya k = Al(prefab, ebeveyn);
            if (k == null) return false;

            k.Go.transform.SetPositionAndRotation(konum, donus);
            k.Go.transform.localScale = Vector3.one * olcek;
            k.Go.SetActive(true);
            k.Ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (renk.HasValue)
            {
                ParticleSystem.MainModule ana = k.Ps.main;
                ana.startColor = renk.Value;
            }
            if (mesh != null) k.Cizer.mesh = mesh;
            k.Ps.Play(true);
            k.Biter = Time.time + omur;
            return true;
        }

        public void Guncelle()
        {
            for (int i = _acik.Count - 1; i >= 0; i--)
            {
                Kopya k = _acik[i];
                if (k.Go != null && Time.time < k.Biter) continue;
                if (k.Go != null) k.Go.SetActive(false);
                _acik.RemoveAt(i);
            }
        }

        public void Temizle()
        {
            foreach (Kopya k in _acik) if (k.Go != null) k.Go.SetActive(false);
            _acik.Clear();
        }

        private Kopya Al(GameObject prefab, Transform ebeveyn)
        {
            if (!_havuz.TryGetValue(prefab, out List<Kopya> liste)) _havuz[prefab] = liste = new List<Kopya>(_sinir);
            Kopya eski = null;
            for (int i = 0; i < liste.Count; i++)
            {
                Kopya k = liste[i];
                if (k.Go == null) continue;
                if (!k.Go.activeSelf) { _acik.Add(k); return k; }
                if (eski == null || k.Biter < eski.Biter) eski = k;
            }
            if (liste.Count >= _sinir) return eski;

            GameObject go = Object.Instantiate(prefab, ebeveyn);
            go.name = prefab.name;
            var yeni = new Kopya { Go = go, Ps = go.GetComponent<ParticleSystem>(), Cizer = go.GetComponent<ParticleSystemRenderer>() };
            if (yeni.Ps == null) { Object.Destroy(go); return null; }
            liste.Add(yeni);
            _acik.Add(yeni);
            return yeni;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class HitFlash : MonoBehaviour
{
    [SerializeField] Color flashColor = new Color(1f, 0.15f, 0.15f, 1f);
    [SerializeField] float duration = 0.12f;

    struct Entry
    {
        public Material material;
        public int property;
        public Color original;
    }

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int LegacyColor = Shader.PropertyToID("_Color");

    readonly List<Entry> entries = new List<Entry>();
    Health health;
    float timer;

    void Awake()
    {
        health = GetComponent<Health>();

        foreach (var r in GetComponentsInChildren<Renderer>())
        {
            if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer)) continue;
            foreach (var m in r.materials)
            {
                int id = m.HasProperty(BaseColor) ? BaseColor : (m.HasProperty(LegacyColor) ? LegacyColor : -1);
                if (id == -1) continue;
                entries.Add(new Entry { material = m, property = id, original = m.GetColor(id) });
            }
        }

        health.OnDamaged += HandleDamaged;
    }

    void OnDestroy()
    {
        if (health != null) health.OnDamaged -= HandleDamaged;
    }

    void HandleDamaged(float amount)
    {
        timer = duration;
    }

    void Update()
    {
        if (timer <= 0f) return;
        timer -= Time.deltaTime;

        foreach (var e in entries)
            e.material.SetColor(e.property, timer > 0f ? Color.Lerp(e.original, flashColor, 0.85f) : e.original);
    }
}
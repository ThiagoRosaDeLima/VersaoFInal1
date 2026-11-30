using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DamageZone : MonoBehaviour
{
    [SerializeField] float damage = 10f;
    [SerializeField] float interval = 0.5f;   // segundos entre um dano e outro
    [SerializeField] float knockback = 8f;

    readonly Dictionary<Health, float> nextHit = new Dictionary<Health, float>();

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;

        if (!TryGetComponent(out Rigidbody rb)) rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    void OnTriggerStay(Collider other)
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        var health = other.GetComponentInParent<Health>();
        if (health == null || health.IsDead) return;
        if (nextHit.TryGetValue(health, out float next) && Time.time < next) return;

        nextHit[health] = Time.time + interval;
        Vector3 dir = health.transform.position - transform.position;
        dir.y = 0f;
        health.TakeDamage(damage, dir, knockback);
    }
}
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Collectible : MonoBehaviour
{
    [SerializeField] int value = 1;
    [SerializeField] float spinSpeed = 140f;
    [SerializeField] float bobHeight = 0.15f;
    [SerializeField] float bobSpeed = 2.5f;

    Vector3 basePosition;
    float phase;

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;

        if (!TryGetComponent(out Rigidbody rb)) rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    void Start()
    {
        basePosition = transform.position;
        phase = Random.value * 6.28f;
    }

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        transform.position = basePosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed + phase) * bobHeight);
    }

    void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        var wallet = other.GetComponentInParent<PlayerWallet>();
        if (wallet == null) return;

        wallet.Add(value);
        Destroy(gameObject);
    }
}
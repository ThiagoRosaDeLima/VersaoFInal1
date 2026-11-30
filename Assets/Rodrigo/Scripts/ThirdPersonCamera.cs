using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Posição")]
    [SerializeField] float pivotHeight = 1.6f;   // altura do ponto que a câmera orbita
    [SerializeField] float distance = 5f;

    [Header("Colisão")]
    [SerializeField] float collisionRadius = 0.25f;
    [SerializeField] float minDistance = 0.6f;
    [SerializeField] LayerMask collisionMask = ~0;   // exclua a layer Player

    Transform target;
    PlayerLook look;
    float currentDistance;
    float distanceVelocity;

    void Start()
    {
        target = transform.parent;
        look = target.GetComponent<PlayerLook>();
        transform.SetParent(null);   // não herda a rotação do jogador
        currentDistance = distance;
    }

    void LateUpdate()
    {
        if (target == null) { Destroy(gameObject); return; }

        Quaternion rot = Quaternion.Euler(look.Pitch, look.Yaw, 0f);
        Vector3 pivot = target.position + Vector3.up * pivotHeight;
        Vector3 dir = rot * Vector3.back;

        // Colisão: se bater em algo, aproxima na hora; ao liberar, volta suave
        float desired = distance;
        if (Physics.SphereCast(pivot, collisionRadius, dir, out RaycastHit hit,
                               distance, collisionMask, QueryTriggerInteraction.Ignore))
        {
            desired = Mathf.Max(minDistance, hit.distance);
        }

        currentDistance = desired < currentDistance
            ? desired
            : Mathf.SmoothDamp(currentDistance, desired, ref distanceVelocity, 0.15f);

        transform.SetPositionAndRotation(pivot + dir * currentDistance, rot);
    }
}
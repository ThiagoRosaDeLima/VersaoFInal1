using System.Collections.Generic;
using UnityEngine;

public class CollectibleSpawner : MonoBehaviour
{
    [SerializeField] GameObject collectiblePrefab;
    [SerializeField] Transform[] points;      // se ficar vazio, usa os filhos deste objeto
    [SerializeField, Min(1)] int amount = 10;
    [SerializeField] float heightOffset = 0.8f;

    void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged += HandleState;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= HandleState;
    }

    void HandleState(GameManager.State state)
    {
        if (state == GameManager.State.Countdown) Spawn();
    }

    void Spawn()
    {
        if (collectiblePrefab == null)
        {
            Debug.LogError("CollectibleSpawner: arraste o prefab da caixa no campo Collectible Prefab.");
            return;
        }

        var spots = new List<Transform>();
        if (points != null && points.Length > 0) spots.AddRange(points);
        else foreach (Transform child in transform) spots.Add(child);

        // Embaralha os pontos
        for (int i = spots.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (spots[i], spots[j]) = (spots[j], spots[i]);
        }

        int count = Mathf.Min(amount, spots.Count);
        for (int i = 0; i < count; i++)
            Instantiate(collectiblePrefab, spots[i].position + Vector3.up * heightOffset, Quaternion.identity);
    }
}
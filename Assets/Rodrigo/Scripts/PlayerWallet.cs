using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWallet : MonoBehaviour
{
    public int Amount { get; private set; }           // saldo atual (o que dá para gastar)
    public int TotalCollected { get; private set; }   // total pego na partida
    public event Action<int> OnChanged;

    PlayerInput pi;
    public int PlayerIndex => pi != null ? pi.playerIndex : 0;

    void Awake()
    {
        pi = GetComponent<PlayerInput>();
    }

    public void Add(int amount)
    {
        if (amount <= 0) return;
        Amount += amount;
        TotalCollected += amount;
        OnChanged?.Invoke(Amount);
    }

    public bool TrySpend(int cost)
    {
        if (cost <= 0 || Amount < cost) return false;
        Amount -= cost;
        OnChanged?.Invoke(Amount);
        return true;
    }
}
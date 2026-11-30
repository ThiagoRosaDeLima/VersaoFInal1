using UnityEngine;

public interface IInteractable
{
    string GetPrompt(GameObject player);   // texto do HUD (pode mudar conforme quem interage)
    float HoldSeconds { get; }             // quanto tempo o jogador precisa segurar o botão
    bool CanInteract(GameObject player);
    void Interact(GameObject player);
}
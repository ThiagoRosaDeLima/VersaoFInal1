using UnityEngine;
using UnityEngine.InputSystem;

public class EndingManager : MonoBehaviour
{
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

    // Quando a contagem começa, os jogadores já existem: dá o papel de cada um
    void HandleState(GameManager.State state)
    {
        if (state != GameManager.State.Countdown) return;

        foreach (var player in PlayerInput.all)
        {
            if (!player.TryGetComponent(out StoryCharacter story))
                story = player.gameObject.AddComponent<StoryCharacter>();

            story.Setup(player.playerIndex == 0
                ? StoryCharacter.Role.Protagonist
                : StoryCharacter.Role.Friend);
        }

        // Com 2 jogadores, o jogador 2 é o amigo: o amigo NPC sai de cena
        if (PlayerInput.all.Count >= 2)
        {
            foreach (var character in StoryCharacter.All.ToArray())
            {
                if (character.CharacterRole == StoryCharacter.Role.Friend && !character.IsPlayer)
                    character.gameObject.SetActive(false);
            }
        }
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying) return;

        StoryCharacter wife = null;
        StoryCharacter friend = null;
        foreach (var c in StoryCharacter.All)
        {
            if (c.CharacterRole == StoryCharacter.Role.Wife) wife = c;
            else if (c.CharacterRole == StoryCharacter.Role.Friend) friend = c;
        }
        if (wife == null) return;

        if (wife.HasRescuer)
        {
            // Quem ficou com a esposa define o final
            gm.EndGame(wife.Rescuer == StoryCharacter.Role.Friend
                ? GameManager.Ending.Betrayal
                : GameManager.Ending.Rescue);
        }
        else if (wife.Eliminated && friend != null && friend.Eliminated)
        {
            gm.EndGame(GameManager.Ending.Revenge);
        }
    }
}
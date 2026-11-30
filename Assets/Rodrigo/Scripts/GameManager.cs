using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum State { Loading, Countdown, Playing, Ended }
    public enum Ending { None, Revenge, Rescue, Betrayal, Meteor }

    public static GameManager Instance { get; private set; }

    [SerializeField] float matchDuration = 300f;   // 5 minutos
    [SerializeField] float countdownDuration = 3f;
    [SerializeField] string menuSceneName = "Menu";

    public State Current { get; private set; } = State.Loading;
    public Ending Outcome { get; private set; } = Ending.None;
    public int PlayerCount { get; private set; }
    public float TimeLeft { get; private set; }
    public float CountdownLeft { get; private set; }
    public float MatchDuration => matchDuration;
    public float Progress01 => 1f - TimeLeft / matchDuration;   // 0 = começo, 1 = meteoro caiu
    public bool IsPlaying => Current == State.Playing;

    public event Action<int> OnGameStarted;
    public event Action<State> OnStateChanged;
    public event Action OnMeteorImpact;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        TimeLeft = matchDuration;
        ApplyCursor();
    }

    void Start()
    {
        StartCoroutine(AutoStart());
    }

    // Espera um frame para todos os scripts se registrarem e então começa a partida
    IEnumerator AutoStart()
    {
        yield return null;
        GameSession.EnsureDefaults();   // se a cena foi aberta direto, joga sozinho
        StartGame(GameSession.Count);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void StartGame(int players)
    {
        if (Current != State.Loading) return;
        PlayerCount = players;
        TimeLeft = matchDuration;
        CountdownLeft = countdownDuration;
        OnGameStarted?.Invoke(players);   // cria os jogadores
        SetState(State.Countdown);
    }

    void Update()
    {
        switch (Current)
        {
            case State.Countdown:
                CountdownLeft -= Time.deltaTime;
                if (CountdownLeft <= 0f)
                {
                    CountdownLeft = 0f;
                    SetState(State.Playing);
                }
                break;

            case State.Playing:
                TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
                if (TimeLeft <= 0f)
                {
                    OnMeteorImpact?.Invoke();
                    Finish(Ending.Meteor);
                }
                break;
        }
    }

    // Chamado pela história quando os jogadores chegam a um final (vingança, resgate ou traição)
    public void EndGame(Ending ending)
    {
        if (Current == State.Playing) Finish(ending);
    }

    void Finish(Ending ending)
    {
        Outcome = ending;
        SetState(State.Ended);
    }

    void SetState(State state)
    {
        Current = state;
        ApplyCursor();
        OnStateChanged?.Invoke(state);
    }

    // Cursor travado durante a partida; livre na tela de fim
    void ApplyCursor()
    {
        bool free = Current == State.Ended;
        Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = free;
    }

    public void RestartSameMode()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        Cursor.lockState = CursorLockMode.None;   // o menu precisa do cursor livre
        Cursor.visible = true;
        SceneManager.LoadScene(menuSceneName);
    }
}
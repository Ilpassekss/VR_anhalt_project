using System;
using System.Reflection.Emit;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using Zenject;

public class MainMenuController : MonoBehaviour
{
    [HideInInspector] public event Action<int> ChangePlayersCount;

    [SerializeField] private int MinCountOfPlayers = 1;
    [SerializeField] private int MaxCountOfPlayers = 4;

    public int PlayersCount => _bowlingGameSessionContainer.PlayersCount;

    public bool CanAddPlayer => PlayersCount < MaxCountOfPlayers;

    public bool CanRemovePlayer => PlayersCount > MinCountOfPlayers;

    private BowlingGameSessionContainer _bowlingGameSessionContainer;
    private StateMachine<IGameState> _highLevelFSM;
    private bool _isLoading;

    [Inject]
    public void Construct(
        [Inject(Id = "BowlingGameSessionContainer")] BowlingGameSessionContainer BowlingGameSessionContainer,
        StateMachine<IGameState> highLevelFSM,
        MainMenuState mainMenuState
    ){
        _bowlingGameSessionContainer = BowlingGameSessionContainer;

        _highLevelFSM = highLevelFSM;

        Initialize();
    }

    private void Initialize()
    {
        _bowlingGameSessionContainer.PlayersCount = Mathf.Clamp(
            _bowlingGameSessionContainer.PlayersCount,
            MinCountOfPlayers,
            MaxCountOfPlayers
        );

        NotifyPlayersCountChanged();
    }

    public void AddPlayer()
    {
        if (!CanAddPlayer)
            return;

        _bowlingGameSessionContainer.PlayersCount++;

        NotifyPlayersCountChanged();
    }

    public void RemovePlayer()
    {
        if (!CanRemovePlayer)
            return;

        _bowlingGameSessionContainer.PlayersCount--;

        NotifyPlayersCountChanged();
    }

    public void GoToBowlingScene()
    {
        if(_isLoading)
            return;
        
        _isLoading = true;

        try
        {
            _highLevelFSM
                .Enter<LoadingState>()
                .LoadScene<GameplayState>(PlayingScene.BowlingOneLineScene,
                () => Debug.Log("out of main menu"));

            _isLoading = false;
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            _isLoading = false;
        }

    }

    private void NotifyPlayersCountChanged()
    {
        ChangePlayersCount?.Invoke(PlayersCount);
    }

}

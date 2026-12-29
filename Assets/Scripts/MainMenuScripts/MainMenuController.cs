using System;
using System.Reflection.Emit;
using UnityEngine;
using Zenject;

public class MainMenuController : MonoBehaviour
{
    [HideInInspector] public event Action<int> ChangePlayersCount;
    [HideInInspector] public event Action GoToBowlingLine;

    private BowlingGameSessionContainer _bowlingGameSessionContainer;
    private StateMachine<IGameState> _highLevelFSM;

    [Inject]
    public void Construct(
        [Inject(Id = "BowlingGameSessionContainer")] BowlingGameSessionContainer BowlingGameSessionContainer,
        StateMachine<IGameState> highLevelFSM
    ){
        _bowlingGameSessionContainer = BowlingGameSessionContainer;
        _highLevelFSM = highLevelFSM;

        SetBowlingGameSessionContainerBasicParam();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void SetBowlingGameSessionContainerBasicParam()
    {
        _bowlingGameSessionContainer.PlayersCount = 1;
        Debug.Log($"BowlingGameSessionContainerBasicParam: {_bowlingGameSessionContainer.PlayersCount}");
    }
}

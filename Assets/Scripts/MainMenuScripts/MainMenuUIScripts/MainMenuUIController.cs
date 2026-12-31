using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MainMenuUIController : MonoBehaviour
{
    [SerializeField] private Button GoToBowlingLineBtn;
    [SerializeField] private Button AddPlayerBtn;
    [SerializeField] private Button MinusPlayerBtn;
    [SerializeField] private TMP_Text CountOfPlayersPanel;

    private MainMenuController _mainMenuController;

    [Inject]
    public void Construct(MainMenuController mainMenuController)
    {
        _mainMenuController = mainMenuController;

        _mainMenuController.ChangePlayersCount += RefreshCountOfPlayersPanel;


        RefreshCountOfPlayersPanel(_mainMenuController.PlayersCount);
    }

    private void OnEnable()
    {
        AddPlayerBtn.onClick.AddListener(OnAddPlayerClicked);
        MinusPlayerBtn.onClick.AddListener(OnRemovePlayerClicked);
        GoToBowlingLineBtn.onClick.AddListener(GoToBowlingLine);
    }

    private void OnDisable()
    {
        AddPlayerBtn.onClick.RemoveListener(OnAddPlayerClicked);
        MinusPlayerBtn.onClick.RemoveListener(OnRemovePlayerClicked);
        GoToBowlingLineBtn.onClick.RemoveListener(GoToBowlingLine);
    }

    private void OnAddPlayerClicked()
    {
        _mainMenuController.AddPlayer();
    }

    private void OnRemovePlayerClicked()
    {
        _mainMenuController.RemovePlayer();
    }

    private void RefreshCountOfPlayersPanel(int playersCount)
    {
        CountOfPlayersPanel.text = playersCount.ToString();
        AddPlayerBtn.interactable = _mainMenuController.CanAddPlayer;
        MinusPlayerBtn.interactable = _mainMenuController.CanRemovePlayer;
    }

    private void GoToBowlingLine()
    {
        _mainMenuController.GoToBowlingScene();
    }

    private void OnDestroy()
    {
        if (_mainMenuController != null)
        {
            _mainMenuController.ChangePlayersCount -= RefreshCountOfPlayersPanel;
        }
    }
}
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
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

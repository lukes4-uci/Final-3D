using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] private GameObject _startGameUI;
    [SerializeField] private GameObject _gameOverUI;

    // Add member variables to store references to all of the UI text.
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private TMP_Text commonText;
    [SerializeField] private TMP_Text uncommonText;
    [SerializeField] private TMP_Text rareText;
    [SerializeField] private TMP_Text commonTextFinal;
    [SerializeField] private TMP_Text uncommonTextFinal;
    [SerializeField] private TMP_Text rareTextFinal;
    


    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;

    private float _timeRemaining;
    private bool _runGame;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        SetGameEnabled(false);
        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        commonText.text = "Common: " + _commonPoints;
        uncommonText.text = "Uncommon: " + _uncommonPoints;
        rareText.text = "Rare: " + _rarePoints;
        if (_runGame)
        {
            _timeRemaining -= Time.deltaTime;
            
            // Update the game timer text.
            timerText.text = "Time remaining: " + Mathf.Max(0f, Mathf.Round(_timeRemaining));

            

            if (_timeRemaining <= 0)
            {
                EndGame();
            }
        }
    }

    // ------------------------------------------------------------------------
    public void StartGame()
    {
        _startGameUI.SetActive(false);
        _gameOverUI.SetActive(false);
        
        SetGameEnabled(true);

        _timeRemaining = _maxTimeSeconds;
        
        // Update the game timer text.
        timerText.text = "Time remaining: " + _timeRemaining;

    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    // ------------------------------------------------------------------------
    private void EndGame()
    {
        
        SetGameEnabled(false);
        _gameOverUI.SetActive(true);
        

        // Update the final score text in the game over UI.
        commonTextFinal.text = _commonPoints + " common";
        uncommonTextFinal.text = _uncommonPoints + " uncommon";
        rareTextFinal.text = _rarePoints + " rare";
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void SetGameEnabled(bool enabled)
    {
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        _player.enabled = enabled;
        _runGame = enabled;
    }

    // ------------------------------------------------------------------------
    // Add a paramter to this method to represent the item's rarity.
    public void CollectItem (CollectableRarity rarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch (rarity)
        {
            case CollectableRarity.common:
                _commonPoints++;
                break;
            case CollectableRarity.uncommon:
                _uncommonPoints++;
                break;
            case CollectableRarity.rare:
                _rarePoints++;
                break;
        }
        

        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    public void RemoveItem (CollectableRarity rarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch (rarity)
        {
            case CollectableRarity.common:
                _commonPoints--;
                break;
            case CollectableRarity.uncommon:
                _uncommonPoints--;
                break;
            case CollectableRarity.rare:
                _rarePoints--;
                break;
        }
        
        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void UpdatePointsText()
    {
        // Update your points text.
        pointsText.text = "Final Score: " + (1 * _commonPoints + 2 * _uncommonPoints + 3 * _rarePoints);
    }
}
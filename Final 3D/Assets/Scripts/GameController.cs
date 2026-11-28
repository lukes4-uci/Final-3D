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
        if (_runGame)
        {
            _timeRemaining -= Time.deltaTime;
            
            // Update the game timer text.
            timerText.text = "Time remaining: " + _timeRemaining;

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
        commonText.text = _commonPoints + " common";
        uncommonText.text = _uncommonPoints + " uncommon";
        rareText.text = _rarePoints + " rare";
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
    public void CollectItem (int rarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch (rarity)
        {
            case 1:
                _commonPoints++;
                break;
            case 2:
                _uncommonPoints++;
                break;
            case 3:
                _rarePoints++;
                break;
        }
        

        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    public void RemoveItem (int rarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch (rarity)
        {
            case 1:
                _commonPoints--;
                break;
            case 2:
                _uncommonPoints--;
                break;
            case 3:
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
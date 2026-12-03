using TMPro;
using Unity.Hierarchy;
using UnityEngine;
using UnityEngine.SceneManagement;
//set up start button first
//then set up environment
//then set up player movement
//Rigidbody = component in Unity that allows us to use physics for objects


public class GameController : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] private GameObject _startGameUI;
    [SerializeField] private GameObject _gameOverUI;

    //Add member variables to store references to all of the UI text.
    //Use TMP_Text (TMP_Pro)
    TMP_Text _startGame;
    TMP_Text _gameOver;
    TMP_Text _maxTime;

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

            //if (_timeRemaining <= 0)
            //{
            //    _maxTime.text = "Time left = " + _timeRemaining;
            //    EndGame();
            //}
        }
    }

    // ------------------------------------------------------------------------
    public void StartGame()
    {
        _startGameUI.SetActive(false);
        _gameOverUI.SetActive(false);
        
        SetGameEnabled(true);

        //_timeRemaining = _maxTimeSeconds;
        //_maxTime.text = "Time left = " + _maxTimeSeconds;
        // Update the game timer text.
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
        //Text_Total = "Final Score: " + ; 
        //int _textTotal = _commonPoints + _uncommonPoints + _rarePoints;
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
    public void CollectItem ()//Rarity rarityCollect)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        //switch (rarityCollect) {
        //    case Rarity.common: _commonPoints += 1; break;
        //    case Rarity.uncommon: _uncommonPoints += 1; break;
        //    case Rarity.rare: _rarePoints += 1; break;
        //}

        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    public void RemoveItem ()//Rarity rarityRemove)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        //switch (rarityRemove)
        //{
        //    case Rarity.common: _commonPoints -= 1; break;
        //    case Rarity.uncommon: _uncommonPoints -= 1; break;
        //    case Rarity.rare: _rarePoints -= 1; break;
        //}

        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void UpdatePointsText()
    {
        // Update your points text.
    }
}
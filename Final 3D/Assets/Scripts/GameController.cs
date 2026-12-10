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
    //TMP_Text _commonMulti;
    //TMP_Text _uncommonMulti;
    //TMP_Text _rareMulti;
    [SerializeField] TMP_Text _finalCommon;
    [SerializeField] TMP_Text _finalUncommon;
    [SerializeField] TMP_Text _finalRare;
    [SerializeField] TMP_Text _ptsCommon;
    [SerializeField] TMP_Text _ptsUncommon;
    [SerializeField] TMP_Text _ptsRare;
    [SerializeField] TMP_Text _total;
    TMP_Text _gameOver;
    TMP_Text _restartButton;
    //public string _strTime;
    [SerializeField] TMP_Text _timeDisplay;

    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;

    public int _totalPoints;

    private float _timeRemaining;
    private bool _runGame;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        SetGameEnabled(false);
        UpdatePointsText();
        //_totalPoints = (_commonPoints + (_uncommonPoints * 2) + (_rarePoints * 3));
        //_timeDisplay.text = _strTime;
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        
        if (_runGame == enabled)
        {


            // Update the game timer text.
            //_timeRemaining -= Time.deltaTime;
            _maxTimeSeconds -= Time.deltaTime;
            //Debug.Log("time display" + _timeDisplay);//solved
            _timeDisplay.SetText(_maxTimeSeconds.ToString());
            //ToShortString(5)
            //NullReference error on _timeDisplay was occuring because I had the game controller script
            //hooked up on both the parent(canvas) and the child(_timeDisplay), I only needed it on canvas
            //_timeDisplay.text = _gameTimer.GetTimeLeft().ToString(); (code from mg3)
            //_timeDisplay.text = "30";
            //_timeDisplay.text = _timeRemaining.ToString();
            //Debug.Log(_timeDisplay == null);
            if (_maxTimeSeconds <= 0)//_maxTimeSeconds < 0 && _timeDisplay.text == "0")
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


        // Update the game timer text.
        _timeRemaining = _maxTimeSeconds;
        _timeDisplay.text = _maxTimeSeconds.ToString();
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
        _totalPoints = (_commonPoints + (_uncommonPoints * 2) + (_rarePoints * 3));
        _total.text = "Final Score: " + _totalPoints;
        // total points, calculated as their #
        // of common items + (# of uncommon items) * 2 + (number of rare items * 3).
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
    public void CollectItem (Rarity rarityCollect)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch (rarityCollect) {
            case Rarity.common: _commonPoints += 1; break;
            case Rarity.uncommon: _uncommonPoints += 1; break;
            case Rarity.rare: _rarePoints += 1; break;
        }

        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    public void RemoveItem (Rarity rarityRemove)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch (rarityRemove)
        {
            case Rarity.common: _commonPoints -= 1; break;
            case Rarity.uncommon: _uncommonPoints -= 1; break;
            case Rarity.rare: _rarePoints -= 1; break;
        }

        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText()
    {
        // Update your points text.
        _finalCommon.text = "Common: " + _commonPoints;
        //Debug.Log("Common Points = " + _finalCommon.text);
        _finalUncommon.text = "Uncommon: " + _uncommonPoints.ToString();
        //Debug.Log("Uncommon Points = " + _finalCommon.text);
        _finalRare.text = "Rare: " + _rarePoints.ToString();
        //Debug.Log("Rare Points = " + _finalCommon.text);
        //_total.text = _totalPoints.ToString();
        //Debug.Log("Total Points = " + _finalCommon.text);
        _ptsCommon.text = "Common: " + _commonPoints.ToString();
        Debug.Log("Common Points = " + _ptsCommon.text);
        _ptsUncommon.SetText("Uncommon: " + _uncommonPoints.ToString());
        Debug.Log("Uncommon Points = " + _ptsUncommon.text);
        _ptsRare.SetText("Rare: " + _rarePoints.ToString());
        
        Debug.Log("Rare Points = " + _ptsRare.text);
        _total.text = _totalPoints.ToString();
        Debug.Log("Total Points = " + _total.text);

    }
}
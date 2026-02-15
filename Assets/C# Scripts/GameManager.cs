using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject startScreen;
    public Text roundText;
    public GameObject gameOverText;
    public GameObject restartButton;

    [Header("Background")]
    public GameObject game_Background;

    [Header("References")]
    public AppleTree appleTree;

    public int currentRound = 1;
    public int maxRounds = 4;
    // Start is called before the first frame update
    void Start()
    {
        startScreen.SetActive(true);
        roundText.gameObject.SetActive(false);
        gameOverText.SetActive(false);
        restartButton.SetActive(false);
        game_Background.SetActive(false);
        appleTree.enabled = false;

    }

    public void UpdateRoundText()
    {
        roundText.text = "Round: " + currentRound;

    }
    // Update is called once per frame
    public void OnStartButtonClicked()
    {
        startScreen.SetActive(false);
        game_Background.SetActive(true);
        roundText.gameObject.SetActive(true);
        UpdateRoundText();
        appleTree.enabled = true;
    }

    public bool isGameOver = false;
    public void GameOver()
    {
        isGameOver = true;
        game_Background.SetActive(true);
        appleTree.StopDropping();
        appleTree.enabled = false;
        roundText.gameObject.SetActive(false);
        gameOverText.SetActive(true);
        restartButton.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI humankilledtext;
    [SerializeField] private int howManyHumanCanKill = 5;
    private int currentKill;
    private int currectScore;


    [SerializeField] private GameObject GameOverScene;
    [SerializeField] private TextMeshProUGUI scoreTextOngameover;
    

    void Start()
    {
        currectScore = 0;
        scoreText.text = currectScore.ToString();
        humankilledtext.text = $"{currentKill}/{howManyHumanCanKill}";

        Time.timeScale = 1;
         GameOverScene.SetActive(false);
    }

    void OnEnable()
    {
        GameEvents.OnEnemyDie += GameEvents_OnEventDie;
        GameEvents.OnHumanDie += GameEvents_OnHumanDie;

    }

    void OnDisable()
    {
        GameEvents.OnEnemyDie -= GameEvents_OnEventDie;
        GameEvents.OnHumanDie -= GameEvents_OnHumanDie;

    }

    private void GameEvents_OnHumanDie()
    {
        currentKill++;
        humankilledtext.text = $"{currentKill}/{howManyHumanCanKill}";
        if (currentKill >= howManyHumanCanKill)
        {
            GameOver();
        }
    }

    private void GameEvents_OnEventDie(int obj)
    {
        currectScore += obj;
        scoreText.text = currectScore.ToString();
    }

    private void GameOver()
    {
        GameOverScene.SetActive(true);
        Time.timeScale = 0;
        scoreTextOngameover.text = currectScore.ToString();
        Debug.Log("GameOVer");
    }


}

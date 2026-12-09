using System;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private int howManyHumanCanKill = 5;
    private int currentKill;
    private int currectScore;

    void Start()
    {
        currectScore = 0;
        scoreText.text = currectScore.ToString();
    }

    void OnEnable()
    {
        GameEvents.OnEnemyDie += GameEvents_OnEventDie;
        GameEvents.OnHumanDie += GameEvents_OnHumanDie;

    }

    private void GameEvents_OnHumanDie()
    {
        currentKill++;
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
        
        Debug.Log("GameOVer");
    }


}

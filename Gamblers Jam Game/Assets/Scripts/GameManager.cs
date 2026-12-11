using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI humankilledtext;
    [SerializeField] private TextMeshProUGUI ZombiePassText;
    [SerializeField] private int howManyHumanCanKill = 5;
    [SerializeField] private int howManyZombieCanPass = 20;
    private int currentKill;
    private int zombiePassed;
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

         Cursor.visible = false;
    }

    void OnEnable()
    {
        GameEvents.OnEnemyDie += GameEvents_OnEventDie;
        GameEvents.OnHumanDie += GameEvents_OnHumanDie;
        GameEvents.OnZombiePass += GameEvents_OnZombiePass;

    }



    void OnDisable()
    {
        GameEvents.OnEnemyDie -= GameEvents_OnEventDie;
        GameEvents.OnHumanDie -= GameEvents_OnHumanDie;
          GameEvents.OnZombiePass -= GameEvents_OnZombiePass;
    }

        private void GameEvents_OnZombiePass()
    {
        zombiePassed++;
        ZombiePassText.text = $"{zombiePassed}/{howManyZombieCanPass}";
        if (zombiePassed >= howManyZombieCanPass)
        {
            GameOver();
        }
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
        Cursor.visible = true;
        GameOverScene.SetActive(true);
        Time.timeScale = 0;
        scoreTextOngameover.text = currectScore.ToString();
        Debug.Log("GameOVer");
    }


}

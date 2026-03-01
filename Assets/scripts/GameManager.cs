using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] TMP_Text GameOverText;
    [SerializeField] TMP_Text ResetButtonText;
    [SerializeField] TMP_Text ScoreBox;
    [SerializeField] EnemySpawner Spawner;

    bool canReset = true;
    int score = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetGame();
    }

    // Update is called once per frame
    void Update()
    {
        ScoreBox.text = "Score: " + score;
    }

    public void SetGame()
    {
        if (canReset)
        {
            score = 0;
            GameOverText.text = "";
            ResetButtonText.text = "";
            ScoreBox.text = "" + score;
            canReset = false;
            Spawner.gate = true;
        }
    }

    public void GameOver()
    {
        GameOverText.text = "GAME OVER PRESS THE RESET BUTTON TO TRY AGAIN";
        ResetButtonText.text = "RESET";

        GameObject[] targets = GameObject.FindGameObjectsWithTag("enemy");
        foreach (GameObject target in targets) 
            Destroy(target);
        canReset = true;
        Spawner.gate = false;
        
    }

    public int Score
    {
        get { return score; }

        set { score += value; }
    }
}

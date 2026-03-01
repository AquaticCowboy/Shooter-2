using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] TMP_Text GameOverText;
    [SerializeField] TMP_Text ResetButtonText;
    [SerializeField] TMP_Text ScoreBox;

    int score = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetGame();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SetGame()
    {
        score = 0;
        GameOverText.text = "";
        ResetButtonText.text = "";
        ScoreBox.text = "" + score;
    }
}

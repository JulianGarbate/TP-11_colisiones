using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class scoreUiManager : MonoBehaviour
{
    public TextMeshProUGUI txt_score;
    public int score = 0;
    // Start is called before the first frame update
    void Start()
    {
        txt_score.text = score.ToString();
    }

    public void AddPointAndUpdateScore()
    {
        score++;
        if(score >= 3)
        {
            txt_score.text = "Ganaste";
        }
        else
        {
        txt_score.text = score.ToString();
        }
    }
}

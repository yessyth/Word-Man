using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Hud : MonoBehaviour
{
    public TextMeshProUGUI txtScore;
    public TextMeshProUGUI txtLives;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        txtScore.text = "Score: "+GameManager.Instance.score.ToString();
        txtLives.text = "Lives: "+GameManager.Instance.lives.ToString();

    }
}

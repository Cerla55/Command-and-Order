using UnityEngine;
using TMPro;

public class pointandclick : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject gameobject;
   private int score = 0; 
   public TMP_Text ScoreText;
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        bool left = Input.GetMouseButtonDown(0);
        bool right =Input.GetMouseButtonDown(1);

        if(right) score -= 1;
        if(left)score += 1;
        if(right || left)UpdateScore();
    }
void UpdateScore()
{
            ScoreText.text = "Score: "+score.ToString();
}
}

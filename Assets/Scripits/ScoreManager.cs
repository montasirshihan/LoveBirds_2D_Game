using UnityEngine;
using TMPro; // for using TextMeshPro

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;//This lets birds talk to this script easily
    public TextMeshProUGUI Redbirdtext;
    public TextMeshProUGUI Bluebirdtext;
    public TextMeshProUGUI TotalScoreText;
    
    public int ScoreRedbird = 0;
    public int ScoreBluebird = 0;
       void Awake()
    {

        if (instance == null)
        {
            instance = this;
        }
    }
    public void AddScore(int playerid)
    {
        if (playerid == 1)
        {
            ScoreRedbird++;
          if (Redbirdtext != null) 
            Redbirdtext.text = "Red Lover: " + ScoreRedbird;
        }
        else if (playerid == 2)
        {
            ScoreBluebird++;
           if (Bluebirdtext != null) 
            Bluebirdtext.text = "Blue Lover: " + ScoreBluebird;
        }

        UpdateTotalScore();
    }
  void UpdateTotalScore()
    {
        int total=ScoreRedbird+ScoreBluebird;
        if (TotalScoreText != null)
        {
            TotalScoreText.text= "Total Love: " + total;
        }
    }
}

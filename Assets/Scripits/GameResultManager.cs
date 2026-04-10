using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class GameResultManager : MonoBehaviour
{

    public static GameResultManager instance;//to talk with the birds
    public GameObject resultpanel;
    public TextMeshProUGUI StatusText;//for creating many msges according to the score

    public TextMeshProUGUI TotalScoreText;//for the totalscore shwoing
    //public TextMeshProUGUI Gameendmsg;//for showing the msg when the game ended 
    public GameObject[] heartIcons; //to add Array of 3 heart images int text
    private int birdsFinished = 0;//to check if two of them hit the deadline or not 

    //for gaming audio effect
    public AudioClip Deathsound;
    private AudioSource audiosource;
    public void Awake()
    {
        instance = this;
        audiosource = GameObject.Find("AudioManager").GetComponent<AudioSource>();
    }
    // Case 1: If any bird hits the walls
    public void GameOverHittingDeadline()
    {
        birdsFinished++;
        if (birdsFinished >= 2)
        {
            //stop the music
            StopBGM();
            ShowResult("True love achieved!", true);
        }
    }

    //case 2 : If both birds reach the deadline
    public void GameOverWallhit()
    {
        StopBGM();
        ShowResult("Love couldn’t survive ", false);
    }
    private void StopBGM()//to stop the bgm when the game ends
    {
        GameObject bgmobject = GameObject.FindWithTag("Game Music");
        if (bgmobject != null)
        {
            AudioSource musicsource = bgmobject.GetComponent<AudioSource>();
            musicsource.Stop();
        }
    }

    public void ShowResult(string showmsg, bool iswin)
    {
        resultpanel.SetActive(true);
        Time.timeScale = 0; // Freeze the game

        if (ScoreManager.instance != null)
        {
            int totalscore = ScoreManager.instance.ScoreRedbird + ScoreManager.instance.ScoreBluebird;
            TotalScoreText.text = "Total Score: " + totalscore;

            if (!iswin)
            {
                audiosource.PlayOneShot(Deathsound);//for making the birds death sound effect
                StatusText.text = "Love couldn’t survive";
                SetHearts(0);
            }
            else
            {
                if (totalscore >= 30)
                {
                    StatusText.text = "True love achieved! ";
                    SetHearts(3);
                }
                else if (totalscore >= 20)
                {
                    StatusText.text = "Love is growing stronger!";
                    SetHearts(2);
                }
                else if (totalscore >= 15)
                {
                    StatusText.text = "Love is trying...";
                    SetHearts(1);
                }
                else
                {
                    StatusText.text = "This Love Will Not Long Last!!";
                    SetHearts(0);

                }

            }

          

        }


    }



    //to set the heart emoji in text
    private void SetHearts(int count)
    {
        for (int i = 0; i < heartIcons.Length; i++)
        {
            heartIcons[i].SetActive(i < count);
        }
    }

}

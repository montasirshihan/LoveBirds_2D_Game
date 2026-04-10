using System.Collections;
using UnityEngine;
//for getting eagle sound in background after some time some time

public class Eagle_Sound : MonoBehaviour
{
    public AudioClip Eaglesound;
    private AudioSource audiosource;

    public float Minwait = 10f;
    public float Maxwait = 20f;

    void Start()
    {
        audiosource = GetComponent<AudioSource>();


        if (audiosource != null && Eaglesound != null)
        {
            // 1. PLAY IMMEDIATELY at the start of the game
            audiosource.PlayOneShot(Eaglesound);
            //2. then play on loop
            StartCoroutine(PlayEagleRandomly());
        }
    }
    IEnumerator PlayEagleRandomly()
    {
        while (true)
        {
            float waittime = Random.Range(Minwait, Maxwait);//so the sound will be played in unpredictable time
            yield return new WaitForSeconds(waittime);

            if (Eaglesound != null)
            {
                audiosource.PlayOneShot(Eaglesound);
            }
        }

    }


}

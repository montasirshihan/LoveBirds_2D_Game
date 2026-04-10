using UnityEngine;

public class DeadLineHit : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) 
        {
            GameResultManager.instance.GameOverHittingDeadline();
        }
    }
}

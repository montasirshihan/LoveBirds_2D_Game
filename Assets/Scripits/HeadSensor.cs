using UnityEngine;

public class HeadCollision : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // If the head touches a Wall tag
        if (other.CompareTag("Walls"))
        {
            Debug.Log("Headshot! Game Over.");
            GameResultManager.instance.GameOverWallhit();
        }
    }
}
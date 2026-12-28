using UnityEngine;

// Lecture 7: an invisible area under the level. Falling into it = Game Over
public class KillZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            LevelManager.instance.GameOver();
        }
    }
}

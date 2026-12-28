using UnityEngine;

// Lecture 8: reaching the flag wins the game
public class FinishFlag : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            LevelManager.instance.WinGame();
        }
    }
}

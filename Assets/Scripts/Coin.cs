using UnityEngine;

// Lecture 7: a coin the player can collect
public class Coin : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            LevelManager.instance.AddCoin(1);
            Destroy(gameObject);
        }
    }
}

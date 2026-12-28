using UnityEngine;

// Lecture 7: the enemy walks back and forth
public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public float distance = 3f;

    // Tick this if the enemy picture looks to the LEFT (like the scorpion)
    public bool artFacesLeft = false;

    private Vector3 startPosition;
    private int direction = 1;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        startPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Move left or right
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);

        // Too far to the right: turn left
        if (transform.position.x > startPosition.x + distance)
        {
            direction = -1;
        }

        // Too far to the left: turn right
        if (transform.position.x < startPosition.x - distance)
        {
            direction = 1;
        }

        // Face the walking direction
        if (artFacesLeft)
        {
            spriteRenderer.flipX = direction > 0;
        }
        else
        {
            spriteRenderer.flipX = direction < 0;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            LevelManager.instance.GameOver();
        }
    }
}

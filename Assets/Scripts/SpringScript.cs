using UnityEngine;

public class SpringScript : MonoBehaviour
{
    [SerializeField] private float launchSpeed = 15f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        LaunchPlayer(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        LaunchPlayer(collision.collider);
    }

    private void LaunchPlayer(Collider2D other)
    {
        PlayerScript player = other.GetComponentInParent<PlayerScript>();
        if (player == null)
        {
            return;
        }

        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, launchSpeed);
        }
    }
}

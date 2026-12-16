using UnityEngine;
using UnityEngine.SceneManagement;

public class SpikeScript : MonoBehaviour
{
    private bool isResetting;

    private void OnTriggerEnter2D(Collider2D other)
    {
        KillPlayer(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        KillPlayer(collision.collider);
    }

    private void KillPlayer(Collider2D other)
    {
        PlayerScript player = other.GetComponentInParent<PlayerScript>();

        if (isResetting || player == null)
        {
            return;
        }

        isResetting = true;
        Destroy(player.gameObject);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

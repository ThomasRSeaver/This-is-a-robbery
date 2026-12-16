using UnityEngine;

public class Coin_Script : MonoBehaviour
{
    private bool collected;

    public static int CoinsCollected { get; private set; }

    public static void ResetCoinsCollected()
    {
        CoinsCollected = 0;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Collect(other.GetComponentInParent<PlayerScript>());
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Collect(collision.collider.GetComponentInParent<PlayerScript>());
    }

    private void Collect(PlayerScript player)
    {
        if (collected || player == null)
        {
            return;
        }

        collected = true;
        CoinsCollected++;
        player.CollectCoin();
        Destroy(gameObject);
    }
}

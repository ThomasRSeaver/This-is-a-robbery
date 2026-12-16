using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CopScript : MonoBehaviour
{
    [SerializeField] private float appearanceDelay = 10f;
    [SerializeField] private float followSpeed = 6f;
    [SerializeField] private float movementMirrorDelay = 1f;
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite[] walkSprites;
    [SerializeField] private float walkAnimationSpeed = 8f;

    private const float PositionSampleInterval = 0.05f;

    private SpriteRenderer spriteRenderer;
    private Collider2D hitbox;
    private PlayerScript player;
    private readonly Queue<Vector3> playerPositionHistory = new Queue<Vector3>();
    private float elapsedTime;
    private float historySampleTimer;
    private bool isChasing;
    private bool isResetting;
    private int currentWalkFrame;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        hitbox = GetComponent<Collider2D>();
        player = FindFirstObjectByType<PlayerScript>();
        spriteRenderer.enabled = false;
        hitbox.enabled = false;
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        historySampleTimer += Time.deltaTime;
        while (historySampleTimer >= PositionSampleInterval)
        {
            playerPositionHistory.Enqueue(player.transform.position);
            historySampleTimer -= PositionSampleInterval;
        }

        int historyLength = Mathf.Max(1, Mathf.CeilToInt(movementMirrorDelay / PositionSampleInterval));
        while (playerPositionHistory.Count > historyLength)
        {
            playerPositionHistory.Dequeue();
        }

        if (!isChasing)
        {
            elapsedTime += Time.deltaTime;
            if (elapsedTime < appearanceDelay)
            {
                return;
            }

            isChasing = true;
            spriteRenderer.enabled = true;
            hitbox.enabled = true;
        }

        Vector3 previousPosition = transform.position;
        Vector3 targetPosition = playerPositionHistory.Peek();
        transform.position = Vector3.MoveTowards(previousPosition, targetPosition, followSpeed * Time.deltaTime);

        float horizontalMovement = transform.position.x - previousPosition.x;
        if (Mathf.Abs(horizontalMovement) > 0.001f)
        {
            spriteRenderer.flipX = horizontalMovement < 0f;
            if (walkSprites != null && walkSprites.Length > 0)
            {
                currentWalkFrame = Mathf.FloorToInt(Time.time * walkAnimationSpeed) % walkSprites.Length;
                spriteRenderer.sprite = walkSprites[currentWalkFrame];
            }
        }
        else if (idleSprite != null)
        {
            spriteRenderer.sprite = idleSprite;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        KillPlayer(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        KillPlayer(other);
    }

    private void KillPlayer(Collider2D other)
    {
        PlayerScript contactedPlayer = other.GetComponentInParent<PlayerScript>();
        if (isResetting || contactedPlayer == null)
        {
            return;
        }

        isResetting = true;
        Destroy(contactedPlayer.gameObject);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

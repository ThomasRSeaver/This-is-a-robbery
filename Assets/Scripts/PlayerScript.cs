using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    // Our model's body
    private Rigidbody2D body;
    private readonly HashSet<Collider2D> groundColliders = new HashSet<Collider2D>();
    private readonly HashSet<Collider2D> orbColliders = new HashSet<Collider2D>();
    private readonly Dictionary<Collider2D, float> wallContacts = new Dictionary<Collider2D, float>();
    private bool canWallJump;
    private float wallJumpControlLockTimer;

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float wallJumpHorizontalForce = 7f;
    [SerializeField] private float wallJumpVerticalForce = 8f;
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite[] walkSprites;
    [SerializeField] private float walkAnimationSpeed = 8f;

    public int CoinsCollected { get; private set; }

    private SpriteRenderer spriteRenderer;
    private int currentWalkFrame;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        canWallJump = IsWallJumpUnlocked();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        float movement = 0f;

        if (keyboard.aKey.isPressed)
        {
            movement -= 1f;
        }

        if (keyboard.dKey.isPressed)
        {
            movement += 1f;
        }

        // Flip the player 180 degrees if moving left.
        if (movement < 0f)
        {
            spriteRenderer.flipX = true;
        }
        else if (movement > 0f)
        {
            spriteRenderer.flipX = false;
        }

        if (wallJumpControlLockTimer > 0f)
        {
            wallJumpControlLockTimer -= Time.deltaTime;
        }
        else
        {
            body.linearVelocity = new Vector2(movement * moveSpeed, body.linearVelocity.y);
        }

        if (movement != 0f && walkSprites != null && walkSprites.Length > 0)
        {
            currentWalkFrame = Mathf.FloorToInt(Time.time * walkAnimationSpeed) % walkSprites.Length;
            spriteRenderer.sprite = walkSprites[currentWalkFrame];
        }
        else if (movement == 0f && idleSprite != null)
        {
            currentWalkFrame = 0;
            spriteRenderer.sprite = idleSprite;
        }

        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            if (groundColliders.Count > 0 || orbColliders.Count > 0)
            {
                body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
                groundColliders.Clear();
            }
            else if (canWallJump && wallContacts.Count > 0)
            {
                body.linearVelocity = new Vector2(GetWallJumpDirection() * wallJumpHorizontalForce, wallJumpVerticalForce);
                wallJumpControlLockTimer = 0.15f;
            }
        }
    }

    public void CollectCoin()
    {
        CoinsCollected++;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        groundColliders.Remove(collision.collider);
        orbColliders.Remove(collision.collider);
        wallContacts.Remove(collision.collider);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        UpdateOrbContact(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        orbColliders.Remove(other);
    }

    private void UpdateGroundContact(Collision2D collision)
    {
        UpdateOrbContact(collision.collider);

        bool isGroundContact = false;
        float wallNormalX = 0f;

        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 normal = collision.GetContact(i).normal;
            if (normal.y > 0.5f)
            {
                isGroundContact = true;
            }

            if (Mathf.Abs(normal.x) > 0.5f)
            {
                wallNormalX = normal.x;
            }
        }

        if (isGroundContact)
        {
            groundColliders.Add(collision.collider);
        }
        else
        {
            groundColliders.Remove(collision.collider);
        }

        if (Mathf.Abs(wallNormalX) > 0.5f)
        {
            wallContacts[collision.collider] = Mathf.Sign(wallNormalX);
        }
        else
        {
            wallContacts.Remove(collision.collider);
        }
    }

    private void UpdateOrbContact(Collider2D other)
    {
        if (other.GetComponentInParent<OrbScript>() != null)
        {
            orbColliders.Add(other);
        }
        else
        {
            orbColliders.Remove(other);
        }
    }

    private float GetWallJumpDirection()
    {
        float totalDirection = 0f;
        foreach (float direction in wallContacts.Values)
        {
            totalDirection += direction;
        }

        if (Mathf.Abs(totalDirection) < 0.01f)
        {
            foreach (float direction in wallContacts.Values)
            {
                return direction;
            }
        }

        return Mathf.Sign(totalDirection);
    }

    private static bool IsWallJumpUnlocked()
    {
        const string levelPrefix = "Level ";
        string sceneName = SceneManager.GetActiveScene().name;
        if (!sceneName.StartsWith(levelPrefix, System.StringComparison.Ordinal))
        {
            return false;
        }

        return int.TryParse(sceneName.Substring(levelPrefix.Length), out int levelNumber) && levelNumber >= 2;
    }
}

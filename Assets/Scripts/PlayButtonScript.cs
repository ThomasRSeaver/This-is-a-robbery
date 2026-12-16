using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayButtonScript : MonoBehaviour
{
    private Collider2D hitArea;

    private void Awake()
    {
        hitArea = GetComponent<Collider2D>();
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        Camera mainCamera = Camera.main;
        if (mouse == null || mainCamera == null || hitArea == null || !mouse.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Vector2 screenPosition = mouse.position.ReadValue();
        float distanceToPlane = Mathf.Abs(mainCamera.transform.position.z - transform.position.z);
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, distanceToPlane));
        if (hitArea.OverlapPoint(worldPosition))
        {
            Coin_Script.ResetCoinsCollected();
            SceneManager.LoadScene("Tutorial");
        }
    }
}

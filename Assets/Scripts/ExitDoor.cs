using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "Level 1";

    private bool isLoading;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLoading || other.transform.root.name != "Player")
        {
            return;
        }

        isLoading = true;
        SceneManager.LoadScene(nextSceneName);
    }
}

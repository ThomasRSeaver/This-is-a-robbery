using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class CoinsEarnedScript : MonoBehaviour
{
    private Text coinsText;

    private void Awake()
    {
        coinsText = GetComponent<Text>();
    }

    private void Start()
    {
        coinsText.text = $"You earned {Coin_Script.CoinsCollected} coins!";
    }
}

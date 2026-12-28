using UnityEngine;
using TMPro;

public class WinScreen : MonoBehaviour
{
    public static WinScreen Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    [SerializeField] private TextMeshProUGUI winnerText;

    public void ShowWinner(string winnerName)
    {
        winnerText.text = $"{winnerName} Wins!";
    }

}

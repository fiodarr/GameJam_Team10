using TMPro;
using UnityEngine;

public class EndGameResult : MonoBehaviour
{
    [SerializeField] private TMP_Text letter;
    [SerializeField] private TMP_Text balance;

    private void Start()
    {
        string name = StartGame.PlayerName;
        int total = EndGameTrigger.Total;

        if (total > 0)
        {
            letter.text = $"Dear {name},\n\nYou did an excellent job capturing the wonderful moments of our beautiful city!\n\nEnclosed is your payment for today's work. We look forward to seeing your next photographs.\n\nKeep up the good work.";
            balance.text = $"Payment: ${total}";
        }
        else
        {
            letter.text = $"{name},\n\nWe asked you to photograph the wonderful sights of our city, not the miserable view outside your window.\n\nYour photographs are unacceptable and do not reflect the happiness of Happy City.\n\nYou are fired.";
            balance.text = total == 0 ? "Final balance: $0" : $"Final balance:${total}";
        }
    }
}

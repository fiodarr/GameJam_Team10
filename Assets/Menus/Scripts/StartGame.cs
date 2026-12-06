using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StartGame : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInput;

    public static string PlayerName { get; private set; }

    public void LoadGameplay()
    {
        if (string.IsNullOrWhiteSpace(nameInput.text))
            PlayerName = "Peter Parker";

        PlayerName = nameInput.text.Trim();

        SceneManager.LoadScene("MainLevel");
    }
}
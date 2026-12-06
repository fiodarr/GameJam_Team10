using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StartGame : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private SceneFade fade;

    public static string PlayerName { get; private set; }

    public void LoadGameplay()
    {
        if (string.IsNullOrWhiteSpace(nameInput.text))
            PlayerName = "Peter Parker";
        else
        PlayerName = nameInput.text.Trim();

        GetComponent<Button>().interactable = false;
        fade.Begin("MainLevel");
    }
}
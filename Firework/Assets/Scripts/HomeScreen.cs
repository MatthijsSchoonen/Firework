using UnityEngine;
using UnityEngine.SceneManagement;
public class HomeScreen : MonoBehaviour
{
    [SerializeField] private GameObject homeScreenUI;
    [SerializeField] private GameObject CreditsUI;

    private bool creditsActive = false;

    public void StartGame()
    {
        // change second range based on how many levels you have in your build settings +1 
        int randomLevel = Random.Range(1, 4);

        SceneManager.LoadScene(randomLevel);
    }

    public void ToggleCredits()
    {
        creditsActive = !creditsActive;
        homeScreenUI.SetActive(!creditsActive);
        CreditsUI.SetActive(creditsActive);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}

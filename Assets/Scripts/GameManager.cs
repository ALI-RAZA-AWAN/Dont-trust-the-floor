using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int mainMenuBuildIndex;

    private const string UnlockedLevelKey = "UnlockedLevel";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void CompleteLevel()
    {
        int nextBuildIndex = SceneManager.GetActiveScene().buildIndex + 1;
        int highestUnlocked = PlayerPrefs.GetInt(UnlockedLevelKey, 0);
        if (nextBuildIndex > highestUnlocked)
        {
            PlayerPrefs.SetInt(UnlockedLevelKey, nextBuildIndex);
            PlayerPrefs.Save();
        }

        if (nextBuildIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextBuildIndex);
        else
            SceneManager.LoadScene(mainMenuBuildIndex);
    }

    public bool IsLevelUnlocked(int buildIndex)
    {
        return buildIndex >= 0 && buildIndex < SceneManager.sceneCountInBuildSettings &&
               buildIndex <= PlayerPrefs.GetInt(UnlockedLevelKey, 0);
    }
}

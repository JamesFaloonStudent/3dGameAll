using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class BootScript : MonoBehaviour
{
    // Must match the scene file name exactly (the file is spelled "FinaExam")
    private const string MAIN_MENU_SCENE = "FinaExamMainMenu";

    [SerializeField]
    private float loadingTime = 10f;

    [SerializeField]
    private TextMeshProUGUI loadingText;

    void Awake()
    {
        if (loadingText == null)
        {
            Debug.LogError("Loading text reference is not assigned in the inspector.");
        }

        StartCoroutine(LoadMainMenu());
    }

    // Wait for loadingTime seconds while showing the progress, then load the main menu
    private IEnumerator LoadMainMenu()
    {
        float elapsedTime = 0f;

        while (elapsedTime < loadingTime)
        {
            UpdateLoadingText(elapsedTime / loadingTime * 100f);
            yield return null;
            elapsedTime += Time.deltaTime;
        }

        UpdateLoadingText(100f);
        SceneManager.LoadScene(MAIN_MENU_SCENE);
    }

    private void UpdateLoadingText(float percentage)
    {
        if (loadingText != null)
        {
            // Round down so 100% only shows once loading has finished
            loadingText.text = Mathf.FloorToInt(percentage) + "%";
        }
    }
}

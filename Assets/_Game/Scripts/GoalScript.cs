using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class GoalScript : MonoBehaviour
{
    // Must match the scene file name exactly (the file is spelled "FinaExam")
    private const string MAIN_MENU_SCENE = "FinaExamMainMenu";

    private bool triggered;

    // Runs when the component is added in the editor: make sure the collider is a trigger
    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;
            SceneManager.LoadScene(MAIN_MENU_SCENE);
        }
    }
}

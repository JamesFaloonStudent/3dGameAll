using UnityEngine;

public class ClearingPlayerPrefs : MonoBehaviour
{

    public void ClearPlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("PlayerPrefs cleared.");
    }
   
}

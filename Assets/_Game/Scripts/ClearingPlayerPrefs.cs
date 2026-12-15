using UnityEngine;

public class ClearingPlayerPrefs : MonoBehaviour
{

    public void ClearPlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        UpdateHUD();
        Debug.Log("PlayerPrefs cleared.");
    }

    // The HUD persists across scenes, so it can't be assigned in the inspector and is found at runtime
    private void UpdateHUD()
    {
        foreach (PlayerPrefsHUDController hud in FindObjectsByType<PlayerPrefsHUDController>())
        {
            hud.UpdateNPC1ClickedCounterText();
            hud.UpdateNPC2ClickedCounterText();
            hud.UpdateNPC3ClickedCounterText();
        }
    }

}

using UnityEngine;
using UnityEngine.InputSystem;
public class RaycastClick : MonoBehaviour
{
    // Number of clicks it takes to destroy an NPC
    private const int CLICKS_TO_DESTROY = 5;

    public bool useMouseInput = true;
    protected bool wasMousedClicked = false;

    protected bool checkMouseClick = true;

    public Vector3 target = Vector3.zero;


    void Update()
    {
        CheckMouseInput();
    }


    protected void CheckMouseInput()
    {
        wasMousedClicked = false;

        // wasPressedThisFrame so that holding the button only counts as one click
        if (useMouseInput && checkMouseClick && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.value);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 100))
            {
                target = hit.point;
                wasMousedClicked = true;
                CheckNPCClicked(hit.collider);
            }
        }

    }

    // Each NPC is identified by the script that drives it
    private void CheckNPCClicked(Collider clickedCollider)
    {
        PlayerPrefsHUDController hud = FindAnyObjectByType<PlayerPrefsHUDController>();

        Npc1SteeringAgent npc1 = clickedCollider.GetComponentInParent<Npc1SteeringAgent>();
        if (npc1 != null)
        {
            CountClick(PlayerPrefsHUDController.NPC1_CLICKED, npc1.gameObject);
            if (hud != null) hud.UpdateNPC1ClickedCounterText();
            return;
        }

        NPC2FSMController npc2 = clickedCollider.GetComponentInParent<NPC2FSMController>();
        if (npc2 != null)
        {
            CountClick(PlayerPrefsHUDController.NPC2_CLICKED, npc2.gameObject);
            if (hud != null) hud.UpdateNPC2ClickedCounterText();
            return;
        }

        NPC3FSMController npc3 = clickedCollider.GetComponentInParent<NPC3FSMController>();
        if (npc3 != null)
        {
            CountClick(PlayerPrefsHUDController.NPC3_CLICKED, npc3.gameObject);
            if (hud != null) hud.UpdateNPC3ClickedCounterText();
        }
    }

    // Add one to the NPC's counter. On the last click, destroy the NPC and reset the counter to 0
    private void CountClick(string prefKey, GameObject npc)
    {
        int clickCount = PlayerPrefs.GetInt(prefKey, 0) + 1;

        if (clickCount >= CLICKS_TO_DESTROY)
        {
            clickCount = 0;
            Destroy(npc);
        }

        PlayerPrefs.SetInt(prefKey, clickCount);
        PlayerPrefs.Save();
    }

}

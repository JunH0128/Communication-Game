using TMPro;
using UnityEngine;

public class ObjectiveHelper : MonoBehaviour
{
    public TMP_Text objectiveText;
    public GameObject scanPulse;
    public DroneInventory drone;
    public MonsterManager monster;
    public int scrapNeeded = 6;

    int step;
    int delivered;
    int lastCarried;
    string shown = "";
    float flashTime;
    float startHeading;
    

    
    void Update() // method to update the objective text based on the current game state
    {
        if (step == 0 && scanPulse.activeSelf) { step = 1; startHeading = drone.transform.eulerAngles.y; }
        if (step == 1 && Mathf.Abs(Mathf.DeltaAngle(startHeading, drone.transform.eulerAngles.y)) > 45f) step = 2;
        if (step <= 2 && drone.CarriedScrap > 0) step = 3;

        if (drone.CarriedScrap < lastCarried)
        {
            delivered += lastCarried;
            if (step == 3) step = 4;
        }
        lastCarried = drone.CarriedScrap;

        Show(PickText());

        float t = Time.time - flashTime;
        objectiveText.color = t < 1.5f && Mathf.Repeat(t * 4f, 1f) < 0.5f ? Color.white : new Color(0.43f, 1f, 0.62f);
    }

    // The door and drone loss interrupt the normal steps
    string PickText() // method to determine the appropriate objective text based on the current game state
    {
        if (!drone.gameObject.activeInHierarchy) return "SIGNAL LOST\nThe drone was destroyed.";
        if (delivered >= scrapNeeded) return "TRANSMITTER ONLINE\nYou fixed the transmitter.";
        if (monster.IsHeavyBanging) return "THE DOOR IS BREAKING!\nLeft click to pick up the screwdriver, look at a bolt and press E. Fix all 3 bolts.";

        if (step == 0) return "Scan for scrap\nLeft click the panel buttons: enter • • • then Transmit. All codes are on the Drone Control board in front of you.";
        if (step == 1) return "Turn the drone\nLeft is • — —, Right is — — •. The radar arrow shows where it faces.";
        if (step == 2) return "Collect scrap\nForward is — — —. Press Transmit alone to repeat the last command. Reach an orange diamond, avoid red dots.";
        if (step == 3) return "Bring it home\nFly back into the cyan box to deposit your scrap (you carry " + drone.MaxScrap + " max).";
        return "Repair the transmitter\nScrap delivered " + delivered + "/" + scrapNeeded;
    }

    void Show(string text)
    {
        if (text == shown) return;
        shown = text;
        objectiveText.text = text;
        flashTime = Time.time;
    }   
}

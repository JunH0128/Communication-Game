using UnityEngine;
using TMPro;

public class MorsePanelScript : MonoBehaviour
{
    [SerializeField] private TMP_Text morseText;
    [SerializeField] private DroneController drone;
    [SerializeField] private AudioSource panelAudio;
    [SerializeField] private AudioClip errorSound;

    private string morseCode = "";
    private string lastCode = ""; // Last command that worked

    // Adds a dot to the code (max 3 symbols)
    public void AddDot()
    {
        if (morseCode.Length >= 3) // Limit to 3 characters
            return;

        morseCode += ".";
        UpdateScreen();
    }

    // Adds a dash to the code (max 3 symbols)
    public void AddDash()
    {
        if (morseCode.Length >= 3) // Limit to 3 characters
            return;

        morseCode += "-";
        UpdateScreen();
    }

    // Wipes the code typed so far
    public void Clear()
    {
        morseCode = ""; // Clear text after pressing clear
        UpdateScreen();
    }

    // Sends the code to the drone.
    public void Transmit()
    {
        if (morseCode.Length == 0)
        {
            if (lastCode == "") // Nothing to repeat
                return;

            morseCode = lastCode;
        }

        Debug.Log("Transmitting Morse Code: " + morseCode);

        if (!RunCommand(morseCode))
        {
            Debug.Log("Unknown Morse Code: " + morseCode);
            panelAudio.PlayOneShot(errorSound);
            morseText.text = "Unknown Command";
            morseCode = ""; // Clear after transmission
            return;
        }

        lastCode = morseCode;
        morseCode = ""; // Clear after transmission
        UpdateScreen();
    }

    // main method that runs the command 
    private bool RunCommand(string code)
    {
        switch (code)
        {
            case "---":
                drone.MoveForward();
                return true;
            case ".--":
                drone.turnLeft();
                return true;
            case "--.":
                drone.turnRight();
                return true;
            case "...":
                drone.Scan();
                return true;
            default:
                return false;
        }
    }

    // main method that updates the text on the screen
    private void UpdateScreen()
    {
        if (morseCode.Length == 0)
        {
            if (lastCode == "")
                morseText.text = "Enter Command";
            else
                morseText.text = CommandName(lastCode) + " - facing " + Facing() + "\nTransmit to repeat";
            return;
        }

        string display = "";

        foreach (char symbol in morseCode)
        {
            if (symbol == '.')
                display += "• ";
            else if (symbol == '-')
                display += "— ";
        }

        morseText.text = display;
    }

    // Name shown on the screen for a code
    private string CommandName(string code)
    {
        switch (code)
        {
            case "---": return "Forward";
            case ".--": return "Left";
            case "--.": return "Right";
            case "...": return "Scan";
            default: return "";
        }
    }

    // Compass letter for the way the drone faces 
    private string Facing()
    {
        int quarter = Mathf.RoundToInt(drone.transform.eulerAngles.y / 90f) % 4;
        string[] letters = { "N", "E", "S", "W" };
        return letters[quarter];
    }
}

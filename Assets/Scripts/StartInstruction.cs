using UnityEngine;
using TMPro; 

public class StartInstruction : MonoBehaviour
{
    public TextMeshProUGUI instructionText; 
    public float displayTime = 5f; 

    void Start()
    {
        if (instructionText != null)
        {
            instructionText.gameObject.SetActive(true);
        
            Invoke("HideInstruction", displayTime);
        }
    }

    void HideInstruction()
    {
        instructionText.gameObject.SetActive(false);
    }
}

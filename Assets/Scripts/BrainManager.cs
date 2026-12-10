using System;
using UnityEngine;

public class BrainManager : MonoBehaviour
{
    public bool leftArmSelected;
    public bool rightArmSelected;
    public bool rightLegSelected;
    public bool speechSelected;

    public LimbPlaneMovement leftArm;
    public LimbPlaneMovement rightArm;
    public LimbPlaneMovement leftLeg;
    public LimbPlaneMovement rightLeg;

    public BrainIcon armLIcon;
    public BrainIcon armRIcon;
    public BrainIcon speechIcon;
    public BrainIcon legIcon;

    public bool debugMode;

    [SerializeField] private int limbsSelected;



    public void ToggleSelection(string brainPartName)
    {
        bool isSelected = false;

        switch (brainPartName)
        {
            case "Left Arm":
                leftArmSelected = !leftArmSelected;
                isSelected = leftArmSelected;

                leftArm.isPossessed = !leftArm.isPossessed;

                armLIcon.ToggleIconSelected();

                break;

            case "Right Arm":
                rightArmSelected = !rightArmSelected;
                isSelected = rightArmSelected;

                rightArm.isPossessed = !rightArm.isPossessed;

                armRIcon.ToggleIconSelected();

                break;

            case "Right Leg":
                rightLegSelected = !rightLegSelected;
                isSelected = rightLegSelected;

                rightLeg.isPossessed = !rightLeg.isPossessed;

                legIcon.ToggleIconSelected();

                break;

            case "Speech":
                speechSelected = !speechSelected;
                isSelected = speechSelected;

                speechIcon.ToggleIconSelected();
                break;

            default:
                Debug.LogWarning("Umm, What is this section?:" + brainPartName);
                break;
        }
                
        if (isSelected)
        {
            Debug.Log("Ahh that was clicky: " + brainPartName);

            limbsSelected += 1;
        }
        else
        {
            Debug.Log(brainPartName + "Part deselected");

            limbsSelected -= 1;
        }
        
        

    }
    
    public void ClearSelections()
    {
        leftArmSelected = false;
        rightArmSelected = false;
        rightLegSelected = false;
        speechSelected = false;

        leftArm.isPossessed = false;
        rightArm.isPossessed = false;
        rightLeg.isPossessed = false;
        leftLeg.isPossessed = false;
    }

}

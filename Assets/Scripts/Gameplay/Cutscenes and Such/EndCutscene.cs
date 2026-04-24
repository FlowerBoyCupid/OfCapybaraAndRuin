// Filename:            EndCutscene.cs
// Author:              Dayton Hoban
// Creation Date:       4/5/2026
// Last Modified:       4/12/2026
// Current Version:     0.1.0.1
// Project:             Solo Project
// Purpose:             Handles ending evil twin brother cutscene before credits
// Version Changes:     Changed variable names to match C# standards

using UnityEngine;
using UnityEngine.SceneManagement;

public class EndCutscene : Cutscene
{
    [SerializeField]
    [Tooltip("The light ray to be spawned during the cutscene.")]
    public GameObject LightRayObject;
    
    [SerializeField]
    [Tooltip("The shadow particles to be spawned during the cutscene.")]
    public GameObject ShadowParticlesObject;

    // Name:        HandleCutscene
    // Description: Handles extra cutscene functionality whenever the cutscene is played
    // Parameters:  None
    // Returns:     None
    protected override void HandleCutscene()
    {
        // Disable camera rotation
        Camera.CameraRotation = false;
        
        // Reset camera to default rotation
        Camera.ResetCameraRotation();
        
        // If current voiceline/light ray object noise has stopped playing
        if (!Voicelines[currentVoiceline].isPlaying)
        {
            switch (currentVoiceline)
            {
                // First voiceline has ended
                case 0:
                    // Spawn in light ray object
                    LightRayObject.SetActive(true);
                    break;
                // Light ray turns on noise has ended
                case 1:
                    ShadowParticlesObject.SetActive(true);
                    break;
            }
           
            currentVoiceline++;
            Voicelines[currentVoiceline].Play();
        }
    }

    // Name:        StopCutscene
    // Description: Handles cutscene ending
    // Parameters:  None
    // Returns:     None
    protected override void StopCutscene()
    {
        // load credits scene
        SceneManager.LoadScene("CreditsScene");
    }
}

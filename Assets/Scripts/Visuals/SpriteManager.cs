// Filename:            SpriteManager.cs
// Author:              Dayton Hoban
// Creation Date:       3/28/2026
// Last Modified:       3/30/2026
// Current Version:     0.1.0
// Project:             Solo Project
// Purpose:             Script that is attached to 2D Sprites to allow for billboarding
// For Importing Sprites used help from: https://youtu.be/UcYfEfJW_mk?si=0KWtEHZbyyUh8kZx

using UnityEngine;

public class SpriteManger : MonoBehaviour
{
    [SerializeField]
    public CameraController CameraController;
    
    // Name:        LateUpdate
    // Description: Updates every frame after everything has finished moving
    // Parameters:  None
    // Returns:     None
    private void LateUpdate()
    {
        transform.forward = CameraController.transform.forward;
    }
}

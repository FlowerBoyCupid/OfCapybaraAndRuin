// Filename:            IntroCutscene.cs
// Author:              Dayton Hoban
// Creation Date:       4/5/2026
// Last Modified:       4/5/2026
// Current Version:     0.1.0
// Project:             Solo Project
// Purpose:             Handles intro cutscene

using UnityEngine;

public class IntroCutscene : Cutscene
{
    // Name:        OnAwake
    // Description: Handles any extra on awake functionality
    // Parameters:  None
    // Returns:     None
    protected override void OnAwake()
    {
        PlayCutscene();
    }
}

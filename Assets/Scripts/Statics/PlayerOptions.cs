// Filename:            PlayerOptions.cs
// Author:              Professor Wolfe
// Modified by:         Dayton Hoban
// Creation Date:       1/26/2026
// Last Modified:       4/4/2026
// Current Version:     0.1.2
// Previous Version:    0.1.1
// Project:             Solo Project
// Purpose:             A script that contains all of the player's settings for the given session
// Version Changes:     Added support for voice volume

using UnityEngine;

public static class PlayerOptions
{
    // The volume of the game's music
    public static float MusicVolume { get; set; } = 0;

    // The volume of the game's sound effects
    public static float SFXVolume { get; set; } = 1;
    
    // The volume of the game's sound effects
    public static float VoiceVolume { get; set; } = 1;
}

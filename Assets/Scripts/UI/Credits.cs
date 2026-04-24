// Filename:            Credits.cs
// Author:              Dayton Hoban
// Creation Date:       4/3/2026
// Last Modified:       4/11/2026
// Current Version:     0.1.0.1
// Project:             Solo Project
// Purpose:             Handles the credit scene
// Versions Changes:    Changed some variable names to match C# standards
// Used this video to learn video player process: https://youtu.be/-XzVq7qIuys?si=sCf10Dzf8OpKr4oi

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class Credits : MonoBehaviour
{
    private bool _hasVideoStarted = false;
    
    private VideoPlayer _videoPlayer;
    
    // Name:        Awake
    // Description: Ran when object is loaded in
    // Parameters:  None
    // Returns:     None
    void Awake()
    {
        _videoPlayer = GetComponent<VideoPlayer>();
    }
    
    // Name:        Update
    // Description: Ran every frame
    // Parameters:  None
    // Returns:     None
    void Update()
    {
        // if video has played
        if (_hasVideoStarted && !_videoPlayer.isPlaying)
            CreditsToMainMenu();
        else if (!_videoPlayer.isPlaying)
            _videoPlayer.Play();
        // if video has started playing
        else
            _hasVideoStarted = true;
    }
    
    // Name:        CreditsToMainMenu
    // Description: Transitions to main menu scene
    // Parameters:  None
    // Returns:     None
    private void CreditsToMainMenu()
    {
        SceneManager.LoadScene("MenuScene");
    }
}

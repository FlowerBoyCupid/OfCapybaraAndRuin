// Filename:            MainMenu.cs
// Author:              Professor Wolfe
// Modified by:         Dayton Hoban
// Creation Date:       1/29/2026
// Last Modified:       4/3/2026
// Current Version:     0.1.3.0
// Previous Version:    0.1.2.1
// Project:             Solo Project
// Purpose:             Handles the main menu scene transitions
// Version Changes:     Added function to go to credits scene from main menu

using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField]
    [Tooltip("The initial screen UI")]
    private GameObject _mainScreen;

    [SerializeField]
    [Tooltip("The audio settings screen UI")]
    private GameObject _audioScreen;

    // Name:        Start
    // Description: Called immediately before its first Update frame
    // Parameters:  None
    // Returns:     None
    void Start()
    {
        _mainScreen.SetActive(true);
        _audioScreen.SetActive(false);
    }

    // Name:        MainToGame
    // Description: Transitions from the main screen to the game scene
    // Parameters:  None
    // Returns:     None
    public void MainToGame()
    {
        SceneManager.LoadScene("MainGameScene");
    }

    // Name:        GameToMain
    // Description: Transitions from the game scene to the main screen
    // Parameters:  None
    // Returns:     None
    public void GameToMain()
    {
        SceneManager.LoadScene("MenuScene");
    }

    // Name:        MainToCredits
    // Description: Transitions from the main scene to credits scene
    // Parameters:  None
    // Returns:     None
    public void MainToCredits()
    {
        SceneManager.LoadScene("CreditsScene");
    }

    // Name:        AudioToMain
    // Description: Transitions from the audio settings screen to the main screen
    // Parameters:  None
    // Returns:     None
    public void AudioToMain()
    {
        _mainScreen.SetActive(true);
        _audioScreen.SetActive(false);
    }

    // Name:        MainToAudio
    // Description: Transitions from the main screen to the audio settings screen
    // Parameters:  None
    // Returns:     None
    public void MainToAudio()
    {
        _mainScreen.SetActive(false);
        _audioScreen.SetActive(true);
    }

    // Name:        ExitGame
    // Description: Closes the game
    // Parameters:  None
    // Returns:     None
    public void ExitGame()
    {
        Application.Quit();
        //# Taken from Google AI on 1/29/2026 upon searching for
        //#   "How to exit game in editor Unity"
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}

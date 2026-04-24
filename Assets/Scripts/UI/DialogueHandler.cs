// Filename:            DialogueHandler.cs
// Author:              Dayton Hoban
// Creation Date:       4/4/2026
// Last Modified:       4/12/2026
// Current Version:     0.1.0.1
// Previous Version:    0.1.0
// Project:             Solo Project
// Purpose:             Script that handles dialogue box and interactions
// Version Changes:     Changed variable names to match C# standards

using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class DialogueHandler : MonoBehaviour
{
    // The singleton user input sourcer
    private InputManager _inputManager;
    
    public TextMeshProUGUI DialogueText;

    private const float _dialogueWaitTime = 0.5f;
    private float _dialogueTimer = _dialogueWaitTime;
    
    // Name:        Awake
    // Description: Called immediately upon the object loading in
    // Parameters:  None
    // Returns:     None
    void Awake()
    {   
        // Set up the singleton
        _inputManager = InputManager.SingletonInstance;
        
        DialogueText = this.transform.gameObject.GetComponentInChildren<TextMeshProUGUI>();
        
        this.transform.gameObject.SetActive(false);
        
        _inputManager.RegisterPulseAction("DialogueAccept", ExitDialogue);
    }

    void Update()
    {
        if (_dialogueTimer > 0)
            _dialogueTimer -= Time.deltaTime;
        else
            _dialogueTimer = 0;
    }

    // https://stackoverflow.com/questions/46814081/unity-start-function-after-set-a-gameobject-active
    private void OnEnable()
    {
        _dialogueTimer = _dialogueWaitTime;
    }
    
    public void LoadDialogue(string dialogue)
    {
        DialogueText.text = dialogue;
        this.transform.gameObject.SetActive(true);
        
        _inputManager.ToggleGameplayControls(false);
    }

    private void ExitDialogue()
    {
        if (this.transform.gameObject.activeInHierarchy && _dialogueTimer == 0)
        {
            this.transform.gameObject.SetActive(false);

            _inputManager.ToggleGameplayControls(true);
            _inputManager.DeregisterPulseAction("DialogueAccept", ExitDialogue);
        }
    }

    private void OnDestroy()
    {
        _inputManager.DeregisterPulseAction("DialogueAccept", ExitDialogue);
    }
}

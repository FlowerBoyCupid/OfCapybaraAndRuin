// Filename:            TalkingStatue.cs
// Author:              Dayton Hoban
// Creation Date:       4/4/2026
// Last Modified:       4/12/2026
// Current Version:     0.1.0.1
// Previous Version:    0.1.0
// Project:             Solo Project
// Purpose:             Script that handles dialogue and animations for the talking statues
// Versions Changes:    Changed some variable names to match C# standards
// Known Issues:        The current system assumes every talking statue has two before puzzle dialogues and two post puzzle dialogues.
//                      The voicelines also must be in the same order as the dialogue. Very clunky :(

using UnityEngine;

public class TalkingStatue : MonoBehaviour
{
    // The singleton user input sourcer
    private InputManager _inputManager;

    [SerializeField]
    private DialogueHandler _dialogueHandler;

    [SerializeField] 
    [Tooltip("Corresponding puzzle that when completed, changes dialogue (in this case, it's the corresponding light door")]
    private GameObject _puzzleTrigger;
    
    [SerializeField] 
    [Tooltip("The dialogue to be said by the talking statue.")]
    public string[] Dialogue;
    
    [SerializeField]
    [Tooltip("Voicelines for the talking statue.")]
    public AudioSource[] Voicelines;

    // The current dialogue and voiceline index 
    private int _currentDialogue = 0;
    
    private bool _isTalking = false;
    private bool _isPlayerInRange = false;
    
    private Animator _animatorController;

    // Name:        Awake
    // Description: Called immediately upon the object loading in
    // Parameters:  None
    // Returns:     None
    void Awake()
    {
        _animatorController = GetComponent<Animator>();
        _inputManager = InputManager.SingletonInstance;
        _inputManager.RegisterPulseAction("DialogueAccept", StartTalking);
    }

    // Name:        Update
    // Description: Called every frame
    // Parameters:  None
    // Returns:     None
    void Update()
    {
        // If dialogue box has been exited, is talking is set to false and current voiceline is terminated
        if (!_dialogueHandler.transform.gameObject.activeSelf)
        {
            _isTalking = false;
            if (Voicelines[_currentDialogue].isPlaying)
                Voicelines[_currentDialogue].Stop();
        }

        // Updated animation based on if statue is talking or not
        if (_isTalking)
            _animatorController.SetBool("Talking", true);
        else
            _animatorController.SetBool("Talking", false);
    }

    // Name:        OnTriggerEnter
    // Description: Called when object enters the trigger
    // Parameters:  Collider collidingObject - the object which entered the trigger
    // Returns:     None
    private void OnTriggerEnter(Collider collidingObject)
    {
        if (collidingObject.tag == "Player")
            _isPlayerInRange = true;
    }
    
    // Name:        OnTriggerExit
    // Description: Called when object exits the trigger
    // Parameters:  Collider collidingObject - the object which entered the trigger
    // Returns:     None
    private void OnTriggerExit(Collider collidingObject)
    {
        if (collidingObject.tag == "Player")
            _isPlayerInRange = false;
    }
    
    // Name:        Start Talking
    // Description: Runs dialogue voicelines and text
    // Parameters:  None
    // Returns:     None
    private void StartTalking()
    {
        if (_isPlayerInRange && !_isTalking)
        {
            // If puzzle has been completed and puzzle dialogue has not been set yet 
            if (_currentDialogue < 2 && !_puzzleTrigger.activeInHierarchy)
                _currentDialogue = 2;
            
            _dialogueHandler.LoadDialogue(Dialogue[_currentDialogue]);
            _isTalking = true;
            
            // Ensure previous voiceline has stopped as well
            if (_currentDialogue > 0)
                Voicelines[_currentDialogue - 1].Stop();
            
            if (!Voicelines[_currentDialogue].isPlaying)
                Voicelines[_currentDialogue].Play();

            // If dialogue is on second state before or after puzzle
            if (_currentDialogue == 0 || _currentDialogue == 2)
                _currentDialogue++;
        }
    }

    // Name:        OnDestroy
    // Description: Called when object is destroyed
    // Parameters:  None
    // Returns:     None
    private void OnDestroy()
    {
        _inputManager.DeregisterPulseAction("DialogueAccept", StartTalking);
    }
}

// Filename:            Cutscene.cs
// Author:              Dayton Hoban
// Creation Date:       4/5/2026
// Last Modified:       4/5/2026
// Current Version:     0.1.0
// Project:             Solo Project
// Purpose:             Parent class for cutscenes

using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public abstract class Cutscene : MonoBehaviour
{
   private InputManager _inputManager;
   
   [SerializeField] 
   [Tooltip("The voicelines played for the cutscene")]
   public AudioSource[] Voicelines;

   [SerializeField] 
   [Tooltip("The current music theme playing")] 
   public AudioSource CurrentMusic;
   
   [SerializeField] 
   [Tooltip("The camera to be used during cutscenes")] 
   public CameraController Camera;

   protected int currentVoiceline = 0;
   protected bool isPlaying { get; private set; }

   // Name:        Awake
   // Description: Called immediately upon object loading in
   // Parameters:  None
   // Returns:     None
   void Awake()
   {
      _inputManager = InputManager.SingletonInstance;

      // Handle extra on awake functionality
      OnAwake();
   }

   // Name:        OnAwake
   // Description: Handles any extra on awake functionality
   // Parameters:  None
   // Returns:     None
   protected virtual void OnAwake()
   {
      
   }

   // Name:        Update
   // Description: Called every frame
   // Parameters:  None
   // Returns:     None
   void Update()
   {
      // If final voiceline has stopped playing
      if (!Voicelines[Voicelines.Length - 1].isPlaying && currentVoiceline == Voicelines.Length - 1 && isPlaying)
         StopCutscene();
      else if (isPlaying)
         HandleCutscene();
   }

   // Name:        PlayCutscene
   // Description: Called immediately upon object loading in
   // Parameters:  None
   // Returns:     None
   protected void PlayCutscene()
   {
      // Pause level music
      CurrentMusic.Pause();
      // Pause player input
      _inputManager.ToggleGameplayControls(false);
      // Play first voiceline by default
      Voicelines[0].Play();
      
      isPlaying = true;
   }

   // Name:        StopCutscene
   // Description: Ends the cutscene by resuming level music and renabling controls
   // Parameters:  None
   // Returns:     None
   protected virtual void StopCutscene()
   {
      // Disable cutscene to be safe
      transform.gameObject.SetActive(false);
      
      isPlaying = false;
      
      // Resume normal controls
      CurrentMusic.Play();
      _inputManager.ToggleGameplayControls(true);
   }

   // Name:        HandleCutscene
   // Description: Virtual function for extra cutscene functionality 
   // Parameters:  None
   // Returns:     None
   protected virtual void HandleCutscene()
   {
      
   }

   // Name:        OnTriggerEnter
   // Description: Called whenever any object has entered the trigger
   // Parameters:  Collider collidingObject - the object that collided with the trigger
   // Returns:     None
   private void OnTriggerEnter(Collider collidingObject)
   {
      if (collidingObject.tag == "Player")
         PlayCutscene();
   }
}

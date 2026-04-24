// Filename:            LightRayHandler.cs
// Author:              Dayton Hoban
// Creation Date:       3/29/2026
// Last Modified:       4/11/2026
// Current Version:     0.1.1.3
// Previous Version:    0.1.1.2
// Project:             Solo Project
// Purpose:             Script to handle light rays and their interactions with doors and mirrors
// Versions Changes:    Changed some variable names to match C# standards
// Known Issues:        When multiple light rays collide with the same mirror, the light rays are deleted then re-instantiated, causing the texture of the mirrors to be unlit when they should be lit (and also causing somewhat of a weird visual effect)

using UnityEngine;

public class LightRayHandler : MonoBehaviour
{
    [SerializeField]
    [Tooltip("The sound effect that is played whenever a light door is destroyed (puzzle solved)")]
    private PuzzleSolveNoisemaker PuzzleSolveNoise;
    
    // Information on spawning a prefab instance: https://discussions.unity.com/t/initializing-a-prefab-via-code/883310/2
    [SerializeField]
    [Tooltip("Copy of light ray prefab to spawn when collided with mirror")]
    public GameObject LightRayPrefab;
    // Instance of the light ray that is spawned
    private GameObject _lightRayInstance;

    // Layermask of the mirror
    private LayerMask _layerMask;
    
    // Mirror hit by light ray
    private MirrorHandler _hitMirror;

    private Light _light;
    
    private bool _lightRaySpawned = false;

    // Name:        Awake
    // Description: Called immediately upon the object loading in
    // Parameters:  None
    // Returns:     None
    void Awake()
    {
        _light = GetComponent<Light>();
        _layerMask = LayerMask.GetMask("Mirror", "LightDoor");
    }
    
    // Name:        FixedUpdate
    // Description: Called every physics tick
    // Parameters:  None
    // Returns:     None
    void FixedUpdate()
    {
        ShootLightRay(transform.position, transform.TransformDirection(Vector3.forward));
    }

    // Name:        ShootLightRay
    // Description: Calculates and shoots a ray to match spotlight ray
    // Parameters:  Vector3 origin - where the ray starts
    //              Vector3 direction - direction where the ray moves
    // Returns:     None
    private void ShootLightRay(Vector3 origin, Vector3 direction)
    { 
        RaycastHit hit;
        
        // Extend the raycast to match the range of the physical lightf
        if (Physics.Raycast(origin, direction, out hit, _light.range, _layerMask))
        {
            //Debug.DrawRay(origin, direction * 250, Color.red);
            
            if (hit.transform.CompareTag("Mirror"))
            {
                OnMirrorHit(hit);
            }
            else
            {
                if (hit.transform.CompareTag("Door"))
                    OnDoorHit(hit);
            }
        }
        else
        {
            // Delight mirror face
            if (_hitMirror != null)
                _hitMirror.LightMirrorFace(false);

            // If not hitting a mirror, destroy reflected light ray
            Destroy(_lightRayInstance);

            _lightRaySpawned = false;
        }
    }
    
    // Name:        OnMirrorHit
    // Description: Creates a light ray "reflected" off the mirror that was hit
    // Parameters:  RaycastHit hit - Mirror that was hit
    // Returns:     None
    private void OnMirrorHit(RaycastHit hit)
    {
        // Only create a new light ray if one hasn't already been spawned
        if (!_lightRaySpawned)
        {
            if (_hitMirror == null)
                _hitMirror = hit.transform.GetComponent<MirrorHandler>();
            
            _hitMirror.LightMirrorFace(true);
            
            // Instantiate a new light ray
            // https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Object.Instantiate.html
            _lightRayInstance = Instantiate(LightRayPrefab, hit.transform.position, Quaternion.LookRotation(hit.transform.TransformDirection(Vector3.back)));
            
            // Pass down the puzzle solve noise to the new light ray
            _lightRayInstance.GetComponent<LightRayHandler>().PuzzleSolveNoise = PuzzleSolveNoise;
            // Dont clone hit mirror
            _lightRayInstance.GetComponent<LightRayHandler>()._hitMirror = null;

            // Offset at where the light ray spawns in relation to the mirror
            Vector3 mirrorLightRayOffset = new Vector3(0, 11, 0);

            // Adds the instantiated light ray's transform parent to the mirrors, so it moves relative to the mirror
            _lightRayInstance.transform.parent = hit.transform;
            
            // Change the position based on the offset and extend out from the mirror slightly
            _lightRayInstance.transform.position = hit.transform.position + mirrorLightRayOffset + hit.transform.TransformDirection(Vector3.back) * 3;
            
            _lightRaySpawned = true;
        }
    }

    // Name:        OnDoorHit
    // Description: Destroys the door the light ray hits
    // Parameters:  RaycastHit hit - Door that was hit
    // Returns:     None
    private void OnDoorHit(RaycastHit hit)
    {
        Debug.Log("Door");
        
        // Puzzle has been solved, play noise 
        PuzzleSolveNoise.Play();

        hit.transform.gameObject.SetActive(false);
    }

    // Name:        OnDestroy
    // Description: Ran when object is deconstructed
    // Parameters:  None
    // Returns:     None
    private void OnDestroy()
    {
        // Delight the mirror face
        if (_hitMirror != null)
            _hitMirror.LightMirrorFace(false);

        // Destroy light ray instance
        Destroy(_lightRayInstance);
    }
}

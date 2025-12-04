using UnityEngine;
using UnityEngine.SceneManagement;

// Handles what happens when the rocket collides with things:
// - Crashes
// - Reaches the finish
// - Debug shortcuts for skipping levels and disabling collisions
public class CollisionHandler : MonoBehaviour
{
    // Delay before loading the next level or reloading after a crash
    [SerializeField] float levelLoadDelay = 2f;

    // Audio clips for success and crash events
    [SerializeField] AudioClip success;
    [SerializeField] AudioClip crash;

    // Particle systems for success and crash effects
    [SerializeField] ParticleSystem successParticles;
    [SerializeField] ParticleSystem crashParticles;

    // Reference to the AudioSource on this object
    AudioSource audioSource;

    // True when we’re already in a transition (e.g. finishing/crashing)
    // so we don’t trigger multiple sequences
    bool isTransitioning = false;

    // Used for debugging: can disable collision reactions with a key press
    bool collisionDisabled = false;

    void Start() 
    {
        // Cache the AudioSource component
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Listen for debug-only keyboard shortcuts each frame
        RespondToDebugKeys();
    }

    void RespondToDebugKeys()
    {
        // Press L to instantly load the next level
        if (Input.GetKeyDown(KeyCode.L))
        {
            LoadNextLevel();
        }
        // Press C to toggle collision handling on/off
        else if (Input.GetKeyDown(KeyCode.C))
        {
            collisionDisabled = !collisionDisabled; // toggle collision
        }
    }

    void OnCollisionEnter(Collision other) 
    {
        // If we're already transitioning or collisions are turned off, ignore this collision
        if (isTransitioning || collisionDisabled)
        {
            return;
        }

        // Check the tag of whatever we collided with and react accordingly
        switch (other.gameObject.tag)
        {
            case "Friendly":
                // Platforms, walls, or objects that don’t kill you
                Debug.Log("This thing is friendly");
                break;
            case "Finish":
                // Reached the goal / landing pad
                StartSuccessSequence();
                break;
            case "Fuel":
                // Example of a collectible – currently only logs a message
                Debug.Log("You picked up fuel");
                break;
            default:
                // Anything else counts as a crash
                StartCrashSequence();
                break;
        }
    }

    void StartSuccessSequence()
    {
        // Prevent further collisions from triggering sequences
        isTransitioning = true;

        // Stop any currently playing engine sound
        audioSource.Stop();

        // Play success sound and particles
        audioSource.PlayOneShot(success);
        successParticles.Play();

        // Disable movement so the player can’t control the rocket anymore
        GetComponent<Movement>().enabled = false;

        // Call LoadNextLevel after a delay
        Invoke(nameof(LoadNextLevel), levelLoadDelay);
    }

    void StartCrashSequence()
    {
        // Prevent further collisions from triggering sequences
        isTransitioning = true;

        // Stop any currently playing engine sound
        audioSource.Stop();

        // Play crash sound and particles
        audioSource.PlayOneShot(crash);
        crashParticles.Play();

        // Disable movement so the player loses control after crash
        GetComponent<Movement>().enabled = false;

        // It was "Reload Level" before, which wouldn’t work.
        Invoke(nameof(ReloadLevel), levelLoadDelay);
    }

    void LoadNextLevel()
    {
        // Get the index of the current scene
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        // Next scene is just the current index + 1
        int nextSceneIndex = currentSceneIndex + 1;

        // If we're at the last scene in Build Settings, loop back to 0
        if (nextSceneIndex == SceneManager.sceneCountInBuildSettings)
        {
            nextSceneIndex = 0;
        }

        // Load the computed next scene
        SceneManager.LoadScene(nextSceneIndex);
    }

    void ReloadLevel()
    {
        // Get the current scene index again
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        // Reload the same scene (restart level)
        SceneManager.LoadScene(currentSceneIndex);
    }
}
using UnityEngine;

// This script handles movement (thrust + rotation) for a rocket.
public class Movement : MonoBehaviour
{
    // How strong the upward thrust is when the engine is firing
    [SerializeField] float mainThrust = 100f;

    // How fast the rocket rotates left/right
    [SerializeField] float rotationThrust = 1f; 

    // Audio clip played when the main engine is active
    [SerializeField] AudioClip mainEngine;

    // Particle system for the main engine visual effect
    [SerializeField] ParticleSystem mainEngineParticles;

    // Reference to the Rigidbody component (for physics movement)
    Rigidbody rb;

    // Reference to the AudioSource component (for playing sounds)
    AudioSource audioSource;
    
    // Can be used later to disable controls when the rocket dies / level ends
    bool isAlive;

    void Start()
    {
        // Cache the Rigidbody and AudioSource components at the start
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Called once per frame; handles input every frame
        ProcessThrust();   
        ProcessRotation();
    }

    void ProcessThrust()
    {
        // Hold Space to thrust upwards
        if (Input.GetKey(KeyCode.Space))
        {
            // Add force relative to the rocket's local "up" direction
            rb.AddRelativeForce(Vector3.up * mainThrust * Time.deltaTime);

            // Start engine sound only if it's not already playing
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(mainEngine);
            }

            // Start engine particles if they're not already playing
            if (!mainEngineParticles.isPlaying)
            {
                mainEngineParticles.Play();
            }
        }
        else
        {
            // When not pressing Space, stop sound and particles
            audioSource.Stop();
            mainEngineParticles.Stop();
        }
    }

    void ProcessRotation()
    {
        // Rotate left when holding A
        if (Input.GetKey(KeyCode.A))
        {
            ApplyRotation(rotationThrust);
        }
        // Rotate right when holding D
        else if (Input.GetKey(KeyCode.D))
        {
            ApplyRotation(-rotationThrust);
        }
        // If neither A nor D is pressed, do nothing (no rotation)
    }

    void ApplyRotation(float rotationThisFrame)
    {
        // Temporarily disable physics-based rotation so we can rotate manually
        rb.freezeRotation = true;

        // Rotate around the Z axis (forward vector) based on input
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.deltaTime);

        // Re-enable physics-based rotation after manual rotation
        rb.freezeRotation = false;
    }
}
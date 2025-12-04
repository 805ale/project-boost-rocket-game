using UnityEngine;

// Makes an object move back and forth smoothly using a sine wave.
public class Oscillator : MonoBehaviour
{
    // The object's position at the start of the game (used as the center of movement)
    Vector3 startingPosition;

    // The maximum distance the object moves from the starting position in each axis
    [SerializeField] Vector3 movementVector;

    // Value between 0 and 1 representing how far along the movement path the object is
    float movementFactor;

    // Time (in seconds) it takes to complete one full oscillation cycle
    [SerializeField] float period = 2f;

    void Start()
    {
        // Record initial position so all oscillation is relative to it
        startingPosition = transform.position;
    }

    void Update()
    {
        // Avoid divide-by-zero if someone sets period to 0
        if (period <= Mathf.Epsilon) { return; }

        // Number of cycles completed so far (grows continuously over time)
        float cycles = Time.time / period;

        // Tau = 2π, a full circle in radians (one complete sine wave cycle)
        const float tau = Mathf.PI * 2;

        // Produces values from -1 to +1 over time, creating smooth oscillation
        float rawSineWave = Mathf.Sin(cycles * tau);

        // Convert -1..1 into 0..1 so movementFactor is always positive
        movementFactor = (rawSineWave + 1f) / 2f;

        // Calculate the actual movement offset based on the movementFactor
        Vector3 offset = movementVector * movementFactor;

        // Update the object’s position
        transform.position = startingPosition + offset;
    }
}
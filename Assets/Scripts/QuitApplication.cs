using UnityEngine;

// Handles quitting the application when the player presses Escape.
// Note: Application.Quit() only works in a built game, not in the Unity Editor.
public class QuitApplication : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        // Detects when the Escape key is pressed (not held)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Quits the built application.
            // This does nothing inside the Unity Editor unless you use EditorApplication.isPlaying = false;
            Application.Quit();

            // Optional: log this so you know it triggered while testing in Editor
            Debug.Log("Quit command issued.");
        }
    }
}
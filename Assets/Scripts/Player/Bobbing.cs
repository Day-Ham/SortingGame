using UnityEngine;

public class Bobbing : MonoBehaviour
{
    [Header("References")]
    public Transform cameraHolder; // Assign your CameraHolder GameObject here

    [Header("Settings")]
    public float bobSpeed = 4.8f;
    public float bobAmount = 0.05f;

    private Vector3 startPosition;
    private float timer = Mathf.PI / 2; // Start at PI/2 to begin at the top of the sine wave

    void Start()
    {
        if (cameraHolder != null)
        {
            startPosition = cameraHolder.localPosition; // Cache the camera's local starting position
        }
    }

    void Update()
    {
        if (cameraHolder == null || UserInput.instance == null)
        {
            return;
        }

        // Read movement from the new Input System (UserInput singleton).
        Vector2 moveInput = UserInput.instance.MoveInput;

        // Check for movement input.
        if (moveInput.x != 0f || moveInput.y != 0f)
        {
            // Increment timer based on speed and time.
            timer += bobSpeed * Time.deltaTime;

            // Calculate the new bobbing position using sine and cosine waves.
            float wavesliceY = Mathf.Sin(timer); // Vertical bob (up and down)
            // Mathf.Abs(Mathf.Sin(timer * 2f)) can be used for a more distinct step effect.

            float wavesliceX = Mathf.Cos(timer); // Optional: Horizontal sway

            // Create a new local position.
            Vector3 newPosition = new Vector3(
                startPosition.x + wavesliceX * bobAmount * 0.5f, // Reduced horizontal effect
                startPosition.y + wavesliceY * bobAmount,
                startPosition.z
            );

            // Apply the position to the camera holder.
            cameraHolder.localPosition = newPosition;
        }
        else
        {
            // If not moving, smoothly return the camera to its resting position.
            timer = Mathf.PI / 2;
            cameraHolder.localPosition = Vector3.Lerp(cameraHolder.localPosition, startPosition, Time.deltaTime * bobSpeed);
        }

        // Reset timer to prevent overflow.
        if (timer > Mathf.PI * 2)
        {
            timer = 0;
        }
    }
}

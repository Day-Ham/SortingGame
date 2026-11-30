using UnityEngine;

/// <summary>
/// Adds a subtle, delayed hand/held-item sway when the player moves the mouse.
/// The held item lags behind the camera and tilts a little, then eases back to rest.
/// Attach to the HoldPoint (or any hand pivot that is a child of the camera).
/// </summary>
public class HandSway : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("The transform to sway. Leave empty to sway this object itself.")]
    [SerializeField] private Transform swayTarget;

    [Header("Position Sway")]
    [SerializeField] private float positionSway = 0.03f;

    [Header("Rotation Sway")]
    [SerializeField] private float rotationSway = 3f;
    [SerializeField] private float rollSway = 2f;

    [Header("Feel")]
    [Tooltip("How quickly the hand catches up. Lower = more delay.")]
    [SerializeField] private float followSpeed = 8f;
    [Tooltip("Scales the raw mouse delta into sway input.")]
    [SerializeField] private float inputScale = 0.05f;
    [SerializeField] private float maxInput = 1f;

    private Vector3 restPosition;
    private Quaternion restRotation;
    private Vector2 sway; // smoothed sway input, roughly -1..1

    void Start()
    {
        if (swayTarget == null)
        {
            swayTarget = transform;
        }

        restPosition = swayTarget.localPosition;
        restRotation = swayTarget.localRotation;
    }

    void Update()
    {
        if (UserInput.instance == null)
        {
            return;
        }

        // Read mouse look delta and scale/clamp it.
        Vector2 raw = UserInput.instance.LookInput * inputScale;
        Vector2 target = new Vector2(
            Mathf.Clamp(raw.x, -maxInput, maxInput),
            Mathf.Clamp(raw.y, -maxInput, maxInput));

        // Smooth, frame-rate independent easing -> gives the delay and return-to-rest.
        float t = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
        sway = Vector2.Lerp(sway, target, t);

        // Lag behind the camera (opposite to look direction).
        Vector3 positionOffset = new Vector3(
            -sway.x * positionSway,
            -sway.y * positionSway,
            0f);

        // Tilt: pitch on X, yaw on Y, roll on Z.
        Vector3 rotationEuler = new Vector3(
            sway.y * rotationSway,
            -sway.x * rotationSway,
            -sway.x * rollSway);

        swayTarget.localPosition = restPosition + positionOffset;
        swayTarget.localRotation = restRotation * Quaternion.Euler(rotationEuler);
    }
}

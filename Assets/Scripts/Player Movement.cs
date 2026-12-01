using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float xLimitRange = 5f;
    [SerializeField] private float yLimitRange = 5f;

    [SerializeField] private float shipRollControl = 20f;
    [SerializeField] private float shipRotationSpeed = 10f;
    [SerializeField] private float shipPitchControl = 20f;

    Vector2 movement;

    void Update()
    {
        ShipTranslation();
        ShipRotation();
    }

    public void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }

    public void ShipTranslation()
    {
        float xOffset = movement.x * moveSpeed * Time.deltaTime;
        float newXPosition = transform.localPosition.x + xOffset;
        float clampedXPosition = Mathf.Clamp(newXPosition, -xLimitRange, xLimitRange);

        float yOffset = movement.y * moveSpeed * Time.deltaTime;
        float newYPosition = transform.localPosition.y + yOffset;
        float clampedYPosition = Mathf.Clamp(newYPosition, -yLimitRange, yLimitRange);

        transform.localPosition = new Vector3(clampedXPosition, clampedYPosition, 0f);
    }

    public void ShipRotation()
    {
        float pitch = -shipPitchControl * movement.y;
        float roll = -shipRollControl * movement.x;

        Quaternion targetRotation = Quaternion.Euler(pitch, 0f, roll);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, shipRotationSpeed * Time.deltaTime); // Smoothly interpolate the rotation of the ship towards the target rotation based on the shipRotationSpeed and deltaTime
    }

}

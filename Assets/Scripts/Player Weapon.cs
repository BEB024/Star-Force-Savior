
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] GameObject[] primaryLasers;
    [SerializeField] GameObject secondaryLaser;

    [SerializeField] RectTransform laserCrosshair;

    [SerializeField] Transform targetPoint;
    [SerializeField] float targetDistance = 100f;

    bool isPrimaryFiring = false;
    bool isSecondaryFiring = false;

    private void Start()
    {
        Cursor.visible = false; // Hide the cursor
    }

    private void Update()
    {
        ProcessFiring();
        MoveCrosshair();
        MoveTargetPoint();
        AimLasers();
    }

    public void OnFirePrimary(InputValue value)
    {
        isPrimaryFiring = value.isPressed; // Update the firing state based on input
    }

    public void OnFireSecondary(InputValue value)
    {
        isSecondaryFiring = value.isPressed; // Update the firing state based on input
    }

    void ProcessFiring()
    {
        foreach (GameObject laser in primaryLasers)
        {
            var primaryEmmissionModule = laser.GetComponent<ParticleSystem>().emission;
            primaryEmmissionModule.enabled = isPrimaryFiring;
        }
            
        var secondaryEmmissionModule = secondaryLaser.GetComponent<ParticleSystem>().emission;
        secondaryEmmissionModule.enabled = isSecondaryFiring; // Enable or disable the emission based on the firing state
    }

    void MoveCrosshair()
    {
        var mouse = Mouse.current;
        if (mouse != null) 
        {
            laserCrosshair.position = mouse.position.ReadValue(); // Move the crosshair to the mouse position
        }
    }

    void MoveTargetPoint()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue(); // Get the mouse position in screen space
        Vector3 targetPointPosition = new Vector3(mousePosition.x, mousePosition.y, targetDistance); // Set the distance from the camera
        targetPoint.position = Camera.main.ScreenToWorldPoint(targetPointPosition); // Convert to world space
    }

    void AimLasers() {
        Vector3 aimDirection = (targetPoint.position - transform.position).normalized; // Calculate the direction to the target point
        Quaternion rotationToTarget = Quaternion.LookRotation(aimDirection); // Create a rotation that looks at the target point
        foreach (GameObject laser in primaryLasers)
        {
            laser.transform.rotation = rotationToTarget; // Rotate the primary laser to face the target point
        }
        secondaryLaser.transform.rotation = rotationToTarget; // Rotate the secondary laser to face the target point
    }

}

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] GameObject[] primaryLasers;
    [SerializeField] GameObject secondaryLaser;

    bool isPrimaryFiring = false;
    bool isSecondaryFiring = false;

    private void Update()
    {
        ProcessFiring();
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
}

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] GameObject primaryLaser;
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
        var primaryEmmissionModule = primaryLaser.GetComponent<ParticleSystem>().emission;
        var secondaryEmmissionModule = secondaryLaser.GetComponent<ParticleSystem>().emission;

        primaryEmmissionModule.enabled = isPrimaryFiring; // Enable or disable the emission based on the firing state
        secondaryEmmissionModule.enabled = isSecondaryFiring; // Enable or disable the emission based on the firing state
    }
}

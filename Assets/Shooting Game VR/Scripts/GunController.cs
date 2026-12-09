using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// This script goes on the GUN itself (same object as the XR Grab Interactable).
// It handles: firing on trigger pull, magazine swapping through the socket,
// muzzle flash, raycast shooting, casing ejection, and the ammo counter.
[RequireComponent(typeof(XRGrabInteractable))]
public class GunController : MonoBehaviour
{
    [Header("Interaction References")]
    [Tooltip("The Grab Interactable on this gun. Used to detect the trigger pull (Activate).")]
    [SerializeField] private XRGrabInteractable grabInteractable;

    [Tooltip("The Socket Interactor that the magazine snaps into.")]
    [SerializeField] private XRSocketInteractor magazineSocket;

    [Header("Animation")]
    [SerializeField] private Animator gunAnimator;

    [Header("Location References")]
    [Tooltip("Empty GameObject at the tip of the barrel. Used for muzzle flash + raycast origin.")]
    [SerializeField] private Transform barrelLocation;

    [Tooltip("Empty GameObject where the shell casing spawns and ejects from.")]
    [SerializeField] private Transform casingExitLocation;

    [Header("Prefabs")]
    [SerializeField] private GameObject muzzleFlashPrefab;
    [SerializeField] private GameObject casingPrefab;

    [Header("Audio")]
    [Tooltip("Single AudioSource on the gun used for all gun sounds.")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip fireSound;
    [SerializeField] private AudioClip reloadSound;
    [SerializeField] private AudioClip noAmmoSound;

    [Header("Shooting Settings")]
    [Tooltip("Only objects on this layer can be hit by the raycast.")]
    [SerializeField] private LayerMask targetLayerMask;
    [SerializeField] private float maxRayDistance = 100f;

    [Header("Casing Ejection Settings")]
    [SerializeField] private float ejectPower = 150f;
    [SerializeField] private float casingDestroyTime = 2f;

    [Header("UI")]
    [Tooltip("Displays current ammo like '8/8'. Shows '--' when no magazine is loaded.")]
    [SerializeField] private TMP_Text ammoText;

    // The magazine that is currently socketed into the gun. Null if none.
    private Magazine currentMagazine;

    private void OnEnable()
    {
        // "Activate" is the trigger-pull event on whichever hand is currently
        // holding this gun via the Grab Interactable, so it automatically
        // works from either controller without extra setup.
        grabInteractable.activated.AddListener(OnTriggerPulled);

        magazineSocket.selectEntered.AddListener(OnMagazineInserted);
        magazineSocket.selectExited.AddListener(OnMagazineRemoved);
    }

    private void OnDisable()
    {
        grabInteractable.activated.RemoveListener(OnTriggerPulled);

        magazineSocket.selectEntered.RemoveListener(OnMagazineInserted);
        magazineSocket.selectExited.RemoveListener(OnMagazineRemoved);
    }

    private void Start()
    {
        UpdateAmmoText();
    }

    // Called automatically when the trigger is pulled on the hand holding the gun.
    private void OnTriggerPulled(ActivateEventArgs args)
    {
        PullTheTrigger();
    }

    private void PullTheTrigger()
    {
        if (currentMagazine != null && currentMagazine.numberOfBullet > 0)
        {
            // Single shot per pull: just fire the animation trigger.
            // The actual shot logic happens on the "Fire" animation event (see Shoot() below).
            gunAnimator.SetTrigger("Fire");
        }
        else
        {
            // No magazine, or magazine is empty.
            audioSource.PlayOneShot(noAmmoSound);
        }
    }

    // ANIMATION EVENT: Call this from the "Fire" event on the fire animation clip.
    public void Shoot()
    {
        currentMagazine.numberOfBullet--;
        UpdateAmmoText();

        audioSource.PlayOneShot(fireSound);

        // Muzzle flash
        if (muzzleFlashPrefab)
        {
            GameObject flash = Instantiate(muzzleFlashPrefab, barrelLocation.position, barrelLocation.rotation);
            Destroy(flash, 2f);
        }

        // Raycast shot - checks only the "Target" layer
        if (Physics.Raycast(barrelLocation.position, barrelLocation.forward, out RaycastHit hit, maxRayDistance, targetLayerMask))
        {
            if (TargetManager.Instance != null)
            {
                TargetManager.Instance.RegisterHit(hit.collider);
            }
        }
    }

    // ANIMATION EVENT: Call this from the "CasingRelease" event on the fire animation clip.
    public void CasingRelease()
    {
        if (!casingExitLocation || !casingPrefab)
            return;

        GameObject tempCasing = Instantiate(casingPrefab, casingExitLocation.position, casingExitLocation.rotation);
        Rigidbody casingRb = tempCasing.GetComponent<Rigidbody>();

        // Same eject behavior as the original script: explosion force + random spin.
        casingRb.AddExplosionForce(
            Random.Range(ejectPower * 0.7f, ejectPower),
            casingExitLocation.position - casingExitLocation.right * 0.3f - casingExitLocation.up * 0.6f,
            1f);

        casingRb.AddTorque(
            new Vector3(0, Random.Range(100f, 500f), Random.Range(100f, 1000f)),
            ForceMode.Impulse);

        Destroy(tempCasing, casingDestroyTime);
    }

    private void OnMagazineInserted(SelectEnterEventArgs args)
    {
        currentMagazine = args.interactableObject.transform.GetComponent<Magazine>();
        audioSource.PlayOneShot(reloadSound);
        UpdateAmmoText();
    }

    private void OnMagazineRemoved(SelectExitEventArgs args)
    {
        currentMagazine = null;
        audioSource.PlayOneShot(reloadSound);
        UpdateAmmoText();
    }

    private void UpdateAmmoText()
    {
        if (!ammoText)
            return;

        if (currentMagazine != null)
        {
            ammoText.text = currentMagazine.numberOfBullet + "/" + currentMagazine.maxBullets;
        }
        else
        {
            ammoText.text = "--";
        }
    }
}
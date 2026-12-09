using UnityEngine;
using TMPro;

// Attach this to a single empty GameObject in the scene (e.g. "TargetManager").
// Drag every target board's Collider into the "Target Colliders" array below.
// No script is needed on the individual target boards themselves.
public class TargetManager : MonoBehaviour
{
    // Simple singleton so GunController can call TargetManager.Instance.RegisterHit(...)
    // without needing a manual Inspector reference on the gun.
    public static TargetManager Instance;

    [Header("Targets")]
    [Tooltip("Drag every target board's Collider here.")]
    [SerializeField] private Collider[] targetColliders;

    [Header("Audio")]
    [Tooltip("AudioSource used to play the metal hit sound.")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip metalHitSound;

    [Header("UI")]
    [Tooltip("Displays the total number of successful hits.")]
    [SerializeField] private TMP_Text scoreText;

    private int totalHits = 0;

    private void Awake()
    {
        Instance = this;
    }

    // Called by GunController when the raycast hits something on the "Target" layer.
    public void RegisterHit(Collider hitCollider)
    {
        // Check if the collider that was hit is one of our registered targets.
        for (int i = 0; i < targetColliders.Length; i++)
        {
            if (targetColliders[i] == hitCollider)
            {
                totalHits++;

                if (scoreText)
                    scoreText.text = totalHits.ToString();

                if (audioSource && metalHitSound)
                    audioSource.PlayOneShot(metalHitSound);

                return;
            }
        }
    }
}
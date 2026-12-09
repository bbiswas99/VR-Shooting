using UnityEngine;

// Goes on the magazine prefab. Just holds ammo data.
public class Magazine : MonoBehaviour
{
    [SerializeField] private int startingBullets = 8;
    public int maxBullets = 8;

    // Current bullet count - public so GunController can read/modify it directly.
    public int numberOfBullet;

    private void Awake()
    {
        numberOfBullet = startingBullets;
    }
}
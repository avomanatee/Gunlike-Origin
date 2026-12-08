using UnityEngine;

public class StatusScript : MonoBehaviour
{
    public enum Stats
    {
        None = 0,
        bulletSpeed,
        bulletDamage,
        ammoSize,
        bulletPierce,
        accuracy,
        healthRegeneration,
        reloadSpeed,


    }
    public enum StatusEffects
    {
        None = 0,
        poisoned,
        slowed,
        weak,
        fragile
    }

    void Start()
    {
        
    }

    
}

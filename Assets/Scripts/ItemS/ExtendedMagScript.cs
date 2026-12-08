using UnityEngine;
public class ExtendedMagScript : ItemScript
{
    // Update is called once per frame

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            OnPickup(ref collision);
            int i = 0;
        }
    }
}

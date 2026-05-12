using UnityEngine;

/// <summary>
/// Attach to a coin object with a Collider2D set to "Is Trigger".
/// On Player trigger, adds to score and destroys the coin.
/// </summary>
public class HeartSimple : MonoBehaviour
{
    public int healAmount = 1;
    public AudioClip healSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        //Get player's health component and add health
        PlayerHealthSimple playerHealth = other.GetComponent<PlayerHealthSimple>();

        //Call the heal method
        if (playerHealth != null)
        {
            playerHealth.Heal(healAmount);
            
            //Play a sound
            if (healSound != null)
                AudioSource.PlayClipAtPoint(healSound, transform.position);
        }

        Destroy(gameObject);
    }
}

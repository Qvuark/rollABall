using UnityEngine;

public abstract class PowerUp : MonoBehaviour
{
    public GameObject pickupVFX;
    public AudioClip pickupSound;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (pickupVFX != null)
            Instantiate(pickupVFX, transform.position, Quaternion.identity);

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        Apply(other.GetComponent<PlayerController>());
        Destroy(gameObject);
    }

    protected abstract void Apply(PlayerController player);
}
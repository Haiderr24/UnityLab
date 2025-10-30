using UnityEngine;

public class DistractorPinCatcher : MonoBehaviour
{
    [Tooltip("Optional thunk sound when a pin is caught")]
    public AudioClip thunkSfx;

    // If you made a Tag named "Pin", prefer CompareTag for speed/clarity
    public bool usePinTag = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        bool isPin = usePinTag ? other.CompareTag("Pin")
                               : other.name.Contains("Pin");

        if (!isPin) return;

        if (thunkSfx) AudioSource.PlayClipAtPoint(thunkSfx, other.transform.position);
        Destroy(other.gameObject); // delete the pin only
    }
}

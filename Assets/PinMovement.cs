using UnityEngine;

public class PinMovement : MonoBehaviour
{
    public float speed = 8f;
    public float lifeSeconds = 6f;

    void Start() { Destroy(gameObject, lifeSeconds); }

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }
}

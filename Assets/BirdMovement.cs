using UnityEngine;

public class DistractorMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 3f;         // horizontal speed
    public bool startFromRight = false;

    [Header("Bobbing")]
    public float ySwayAmp = 0.25f;   // vertical bob amplitude
    public float ySwayFreq = 1.6f;   // bob frequency

    Camera cam;
    float zDist;
    Vector3 dir;
    float baseY;

    void Start()
    {
        cam   = Camera.main;
        zDist = transform.position.z - cam.transform.position.z;

        // initial direction
        dir = startFromRight ? Vector3.left : Vector3.right;

        // flip sprite to face travel direction
        if (dir.x < 0) FlipX(true);

        baseY = transform.position.y;
    }

    void Update()
    {
        // horizontal move
        transform.Translate(dir * speed * Time.deltaTime, Space.World);

        // gentle bob
        float sway = Mathf.Sin(Time.time * ySwayFreq) * ySwayAmp;
        var p = transform.position;
        p.y = baseY + sway;
        transform.position = p;

        // screen edges → bounce & flip
        Vector3 leftEdge  = cam.ViewportToWorldPoint(new Vector3(0f, 0.5f, zDist));
        Vector3 rightEdge = cam.ViewportToWorldPoint(new Vector3(1f, 0.5f, zDist));
        if (transform.position.x < leftEdge.x || transform.position.x > rightEdge.x)
        {
            dir *= -1f;
            FlipX(dir.x < 0);
        }
    }

    void FlipX(bool faceLeft)
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr) sr.flipX = faceLeft;
    }
}

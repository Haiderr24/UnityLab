using UnityEngine;

public class BalloonMovement : MonoBehaviour
{
    public float speed = 3f;

    private SpriteRenderer sr;
    private Vector3 dir = Vector3.right; // start moving to the right
    private Camera cam;
    private float camDist;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        cam = Camera.main;
        camDist = transform.position.z - cam.transform.position.z;
    }

    void Update()
    {
        // move automatically (no input)
        transform.Translate(dir * speed * Time.deltaTime);

        // compute left/right world edges of the camera
        Vector3 leftEdge  = cam.ViewportToWorldPoint(new Vector3(0f, 0.5f, camDist));
        Vector3 rightEdge = cam.ViewportToWorldPoint(new Vector3(1f, 0.5f, camDist));

        // if we pass an edge, flip direction and sprite
        if (transform.position.x < leftEdge.x || transform.position.x > rightEdge.x)
        {
            dir *= -1;
            if (sr != null) sr.flipX = !sr.flipX;
        }
    }
}


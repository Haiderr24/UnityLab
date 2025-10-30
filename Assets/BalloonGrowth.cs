using UnityEngine;
using UnityEngine.SceneManagement;

public class BalloonGrowth : MonoBehaviour
{
    [Header("Growth")]
    public float startDelay = 1.0f;   // when growth starts
    public float interval   = 1.5f;   // how often to grow
    public float step       = 0.1f;   // size increase per tick

    [Header("Too Big Rule")]
    public float maxSize = 2.4f;      // choose your “big enough” size
    public float restartDelay = 0.5f; // small pause before restart

    void Start()
    {
        InvokeRepeating(nameof(Grow), startDelay, interval);
    }

    void Grow()
    {
        transform.localScale += new Vector3(step, step, 0f);

        // If balloon reached the limit → disappear & restart (no points)
        if (transform.localScale.x >= maxSize)
        {
            TooBig();
        }
    }

    void TooBig()
    {
        CancelInvoke(nameof(Grow));           // stop future growth ticks
        Destroy(gameObject);                  // remove the balloon (no scoring path)
        Invoke(nameof(RestartLevel), restartDelay);
    }

    void RestartLevel()
    {
        var scene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(scene);
    }
}

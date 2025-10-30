using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PinPopper : MonoBehaviour
{
    public AudioClip popSfx;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) return;

        if (other.CompareTag("Balloon"))
        {
            // size-based points
            float size = other.transform.localScale.x;
            int points = Mathf.Max(1, Mathf.RoundToInt(8f / Mathf.Max(0.8f, size)));
            if (ScoreManager.I) ScoreManager.I.AddPoints(points);

            if (popSfx) AudioSource.PlayClipAtPoint(popSfx, other.transform.position);

            // pop the balloon
            Destroy(other.gameObject);

            // disable THIS pin so it can't hit anything else, but DO NOT destroy it yet
            var col = GetComponent<Collider2D>();     if (col) col.enabled = false;
            var rb  = GetComponent<Rigidbody2D>();    if (rb)  rb.simulated = false;
            var sr  = GetComponent<SpriteRenderer>(); if (sr)  sr.enabled = false;

            // wait briefly so the pop can be heard, then change scene
            StartCoroutine(LoadNextLevelAfterDelay(0.4f));
        }
    }

    private IEnumerator LoadNextLevelAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        int current = SceneManager.GetActiveScene().buildIndex;
        int total   = SceneManager.sceneCountInBuildSettings;

        // If wrapping back to the first level, reset score first
        if (current + 1 >= total)
        {
            if (ScoreManager.I) ScoreManager.I.ResetScore();
            SceneManager.LoadScene(0);
        }
        else
        {
            SceneManager.LoadScene(current + 1);
        }
    }
}

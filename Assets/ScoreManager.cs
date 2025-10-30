using UnityEngine;
using TMPro;                          // using statements go at the top
using UnityEngine.SceneManagement;
using System.Collections;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager I;     // simple singleton
    public TMP_Text scoreText;        // hook to "ScoreText" in each scene
    public int score { get; private set; }

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (I == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start() => UpdateUI();

    public void AddPoints(int amount)
    {
        score += amount;
        UpdateUI();
    }

    public void ResetScore()
    {
        score = 0;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = "Score: " + score;
    }

    // Rebind the TMP text when a new scene loads
    void OnSceneLoaded(Scene s, LoadSceneMode m)
    {
        if (scoreText == null)
        {
            var go = GameObject.Find("ScoreText");
            if (go) scoreText = go.GetComponent<TMP_Text>();
        }
        UpdateUI();
    }

    // Optional helper: trigger next level after a delay
    public void NextLevelAfter(float delay) => StartCoroutine(_Next(delay));
    private IEnumerator _Next(float delay)
    {
        yield return new WaitForSeconds(delay);
        int cur = SceneManager.GetActiveScene().buildIndex;
        int total = SceneManager.sceneCountInBuildSettings;
        SceneManager.LoadScene((cur + 1 < total) ? cur + 1 : 0);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ScoreDisplay : MonoBehaviour
{
    public float timeLimit = 60f;
    public static float penalty = 0f;
    float timeLeft;
    bool finished = false;
    string message = "";

    void Awake()
    {
        Time.timeScale = 1f;
        Coin.score = 0;
        Coin.total = 0;
        penalty = 0f;
        timeLeft = timeLimit;
    }

    void Update()
    {
        if (!finished)
        {
            timeLeft -= penalty;
            penalty = 0f;
            timeLeft -= Time.deltaTime;

            if (Coin.total > 0 && Coin.score >= Coin.total)
            {
                message = "CLEAR!";
                finished = true;
                Time.timeScale = 0f;
            }
            else if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                message = "GAME OVER";
                finished = true;
                Time.timeScale = 0f;
            }
        }
        else
        {
            var k = Keyboard.current;
            if (k != null && k.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 32;
        GUI.Label(new Rect(20, 20, 400, 50), "Score: " + Coin.score + " / " + Coin.total);
        GUI.Label(new Rect(20, 60, 400, 50), "Time: " + Mathf.CeilToInt(timeLeft));

        if (finished)
        {
            GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height / 2 - 60, 500, 120),
                message + "\nPress R to retry");
        }
    }
}
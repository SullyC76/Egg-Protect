using System.Net.Sockets;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public static int score = 0;

    private void Start()
    {
        score = 0;
    }
    void Update()
    {
        scoreText.text = "Score: " + score.ToString();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Nest"))
        {
            score += 1;
        }
        else if (collision.gameObject.CompareTag("Ground"))
        {
            SceneManager.LoadScene("GameOver");
        }
    }
}

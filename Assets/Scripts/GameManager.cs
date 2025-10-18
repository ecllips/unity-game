using UnityEngine;
using UnityEngine.SceneManagement; // Если понадобится для перезагрузки или перехода на другую сцену
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Elements")]
    public TextMeshProUGUI mushroomCountText;  // TMP-текст для отображения количества грибочков
    public TextMeshProUGUI timerText;          // TMP-текст для таймера

    [Header("Game Settings")]
    public float gameDuration = 60f; // Длительность игры (60 секунд)
    
    private float timeRemaining;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        timeRemaining = gameDuration;
        UpdateMushroomCount(0);
    }

    void Update()
    {
        // Обновляем таймер
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            
            // Проверяем, что поле timerText задано
            if (timerText != null)
            {
                timerText.text = "Time: " + Mathf.Ceil(timeRemaining).ToString() + "s";
            }

            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                EndGame();
            }
        }
    }

    public void UpdateMushroomCount(int count)
    {
        // Если есть ссылка на текст, обновляем
        if (mushroomCountText != null)
        {
            Debug.Log("Time's up! Game Over.");
            mushroomCountText.text = "Mushrooms: " + count.ToString();
        }
    }

    void EndGame()
    {
        Debug.Log("Time's up! Game Over.");
        // Если нужно загрузить сцену GameOver:
        // SceneManager.LoadScene("GameOverScene");
    }
}

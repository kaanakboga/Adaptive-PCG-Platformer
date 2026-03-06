using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Transform player;
    public Transform spawnPoint;

    private float levelStartTime;
    private int deathCount = 0;
    private bool levelFinished = false;

    public int currentDifficulty = 1; // 1 = easiest, ileride artıracağız

    private void Start()
    {
        levelStartTime = Time.time;
        Debug.Log("Level started. Current Difficulty: " + currentDifficulty);
    }

    public void PlayerDied()
    {
        deathCount++;
        player.position = spawnPoint.position;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        Debug.Log("Death Count: " + deathCount);
    }

    public void FinishLevel()
    {
        if (levelFinished) return;

        levelFinished = true;

        float completionTime = Time.time - levelStartTime;

        Debug.Log("LEVEL COMPLETED");
        Debug.Log("Completion Time: " + completionTime.ToString("F2") + " seconds");
        Debug.Log("Death Count: " + deathCount);

        UpdateDifficulty(completionTime, deathCount);
    }

    private void UpdateDifficulty(float completionTime, int deaths)
    {
        // Çok basit ilk kural sistemi
        if (deaths == 0 && completionTime < 15f)
        {
            currentDifficulty++;
            Debug.Log("Player performed very well. Difficulty increased to: " + currentDifficulty);
        }
        else if (deaths >= 3 || completionTime > 30f)
        {
            currentDifficulty--;
            Debug.Log("Player struggled. Difficulty decreased to: " + currentDifficulty);
        }
        else
        {
            Debug.Log("Player performance was balanced. Difficulty stays at: " + currentDifficulty);
        }

        // Difficulty 1'in altına düşmesin
        if (currentDifficulty < 1)
        {
            currentDifficulty = 1;
        }
    }
}
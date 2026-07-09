using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private Image[] healthIcons;

    private int lastHealth = -1;

    private void Start()
    {
        RefreshHealthIcons();
    }

    private void Update()
    {
        if (playerHealth == null)
        {
            return;
        }

        if (lastHealth != playerHealth.currentHealth)
        {
            RefreshHealthIcons();
        }
    }

    private void RefreshHealthIcons()
    {
        Debug.Log(
            $"HealthUI Debug | Object: {gameObject.name} | Scene: {gameObject.scene.name} | " +
            $"playerHealth null: {playerHealth == null} | " +
            $"healthIcons null: {healthIcons == null} | " +
            $"icons length: {(healthIcons == null ? -1 : healthIcons.Length)}"
        );

        if (healthIcons != null)
        {
            for (int i = 0; i < healthIcons.Length; i++)
            {
                Debug.Log($"Health icon {i} null: {healthIcons[i] == null}");
            }
        }

        int currentHealth = Mathf.Clamp(playerHealth.currentHealth, 0, healthIcons.Length);
        lastHealth = currentHealth;

        for (int i = 0; i < healthIcons.Length; i++)
        {
            if (healthIcons[i] != null)
            {
                healthIcons[i].gameObject.SetActive(i < currentHealth);
            }
        }
    }
}
using UnityEngine;

public class GoalZone : MonoBehaviour
{
    const float PulseSpeed = 2.5f;

    Renderer rend;
    Color baseEmission;
    bool allCoinsCollected;

    void Start()
    {
        rend         = GetComponent<Renderer>();
        baseEmission = rend.material.GetColor("_EmissionColor");

        if (GameManager.Instance != null)
            GameManager.Instance.OnCoinsChanged += OnCoinsChanged;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnCoinsChanged -= OnCoinsChanged;
    }

    void OnCoinsChanged(int collected, int total)
    {
        allCoinsCollected = collected >= total;
    }

    void Update()
    {
        if (rend == null) return;
        float pulse      = (Mathf.Sin(Time.time * PulseSpeed) + 1f) * 0.5f;
        float brightness = allCoinsCollected ? (1f + pulse * 1.5f) : (0.15f + pulse * 0.2f);
        rend.material.SetColor("_EmissionColor", baseEmission * brightness);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (!allCoinsCollected) return;
        GameManager.Instance?.ChangeState(GameManager.GameState.LevelComplete);
    }
}

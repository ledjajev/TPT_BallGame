using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public Vector3 spawnPosition;

    Rigidbody rb;
    bool inputEnabled = true;
    const float MaxSpeed = 16f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged += OnStateChanged;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= OnStateChanged;
    }

    void OnStateChanged(GameManager.GameState state)
    {
        inputEnabled = state == GameManager.GameState.Playing;
    }

    void Update()
    {
        if (GameManager.Instance == null) return;

        if (Input.GetKeyDown(KeyCode.Escape))
            GameManager.Instance.TogglePause();

        if (Input.GetKeyDown(KeyCode.R) &&
            GameManager.Instance.CurrentState == GameManager.GameState.Playing)
            GameManager.Instance.RestartLevel();
    }

    void FixedUpdate()
    {
        if (!inputEnabled) return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        rb.AddForce(new Vector3(h, 0f, v) * speed, ForceMode.Acceleration);

        // Cap horizontal speed to avoid runaway velocity
        Vector3 flat = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        if (flat.magnitude > MaxSpeed)
        {
            flat = flat.normalized * MaxSpeed;
            rb.velocity = new Vector3(flat.x, rb.velocity.y, flat.z);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("danger"))
            GameManager.Instance?.TriggerGameOver();
    }
}

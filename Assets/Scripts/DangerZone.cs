using UnityEngine;

public class DangerZone : MonoBehaviour
{
    public enum MoveType { Oscillate, Orbit }

    // ── Shared ─────────────────────────────────────────────────────────────
    public MoveType moveType = MoveType.Oscillate;
    public float    speed    = 2f;

    // ── Oscillate ──────────────────────────────────────────────────────────
    public float   moveDistance = 3f;
    public Vector3 moveAxis     = Vector3.right;

    // ── Orbit ──────────────────────────────────────────────────────────────
    public Vector3 orbitCenter;
    public float   orbitRadius     = 3f;
    public float   orbitSpeed      = 1f;
    public float   orbitStartAngle = 0f;

    Vector3 startPos;
    float   phase;

    void Start()
    {
        startPos = transform.position;
        phase    = Random.Range(0f, Mathf.PI * 2f);
    }

    void Update()
    {
        switch (moveType)
        {
            case MoveType.Oscillate:
                float t = Mathf.Sin(Time.time * speed + phase);
                transform.position = startPos + moveAxis.normalized * (t * moveDistance);
                break;

            case MoveType.Orbit:
                float angle = orbitStartAngle + Time.time * orbitSpeed;
                transform.position = orbitCenter + new Vector3(
                    Mathf.Cos(angle) * orbitRadius,
                    0f,
                    Mathf.Sin(angle) * orbitRadius);
                break;
        }

        // Always spin visually so it looks threatening
        transform.Rotate(
            speed * 50f * Time.deltaTime,
            speed * 35f * Time.deltaTime,
            speed * 20f * Time.deltaTime,
            Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            GameManager.Instance?.TriggerGameOver();
    }
}

using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    const float RotSpeed = 120f;
    const float BobSpeed = 2.5f;
    const float BobAmp   = 0.08f;  // very slight bob – stays at player height

    float startY;
    float timeOffset;

    void Start()
    {
        startY     = transform.position.y;
        timeOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    void Update()
    {
        transform.Rotate(0, RotSpeed * Time.deltaTime, 0, Space.World);
        float y = startY + Mathf.Sin(Time.time * BobSpeed + timeOffset) * BobAmp;
        transform.position = new Vector3(transform.position.x, y, transform.position.z);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        GameManager.Instance?.CollectCoin();
        Destroy(gameObject);
    }
}

using UnityEngine;

public class EnemyChaseSimple : MonoBehaviour
{
    public float speed = 1000f;
    public float stopDistance = 0.5f;
    public string playerTag = "Player";

    private Transform player;

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag(playerTag);
        if (playerObj != null) player = playerObj.transform;
    }

    void Update()
    {
        if (player == null) return;
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > stopDistance)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            transform.position += direction * speed * Time.deltaTime;
        }
    }
}
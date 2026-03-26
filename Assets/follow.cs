using UnityEngine;

public class Follow : MonoBehaviour
{
    public Transform player;
    public float smoothness = 2f;

    void Update()
    {
        // ===== check player còn tồn tại =====
        if (FindObjectOfType<Player>() == null) return;

        Vector3 targetPos = new Vector3(player.position.x, transform.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothness * Time.deltaTime);
    }
}
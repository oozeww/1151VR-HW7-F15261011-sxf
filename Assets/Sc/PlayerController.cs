
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float fallY = -5f;

    private Rigidbody rb;
    private Vector2 input;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (GameDirector.Instance != null &&
            GameDirector.Instance.IsGameOver)
            return;

        // WASD 和方向键输入
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");

        // 检测角色是否掉下平台
        if (transform.position.y < fallY)
        {
            if (GameDirector.Instance != null)
            {
                GameDirector.Instance.EndGame();
            }
        }
    }

    void FixedUpdate()
    {
        if (GameDirector.Instance != null &&
            GameDirector.Instance.IsGameOver)
        {
            rb.velocity = Vector3.zero;
            rb.isKinematic = true;
            return;
        }

        // 保留 Y 轴速度，让重力继续生效
        Vector3 velocity = rb.velocity;

        Vector3 movement = new Vector3(
            input.x, 0f, input.y
        ).normalized;

        velocity.x = movement.x * moveSpeed;
        velocity.z = movement.z * moveSpeed;

        rb.velocity = velocity;
    }
}

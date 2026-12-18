using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    Animator animator;
    float jumpForce = 680.0f;
    float walkForce = 5.0f;
    float maxWalkSpeed = 2.0f;

    void Start()
    {
        Application.targetFrameRate = 60;
        this.rigid2D = GetComponent<Rigidbody2D>();
        this.animator = GetComponent<Animator>();
    }

    void Update()
    {
        bool jumpPressed = false;
        int key = 0;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            jumpPressed = Keyboard.current.spaceKey.wasPressedThisFrame;
            if (Keyboard.current.rightArrowKey.isPressed) key = 1;
            if (Keyboard.current.leftArrowKey.isPressed) key = -1;
        }
#else
        jumpPressed = Input.GetKeyDown(KeyCode.Space);
        if (Input.GetKey(KeyCode.RightArrow)) key = 1;
        if (Input.GetKey(KeyCode.LeftArrow)) key = -1;
#endif

        // 跳躍
        if (jumpPressed && Mathf.Abs(this.rigid2D.linearVelocity.y) < 0.01f)
        {
            if (this.animator != null)
            {
                this.animator.SetTrigger("JumpTrigger");
            }
            this.rigid2D.AddForce(transform.up * this.jumpForce);
        }

        // 角色的速度
        float speedx = Mathf.Abs(this.rigid2D.linearVelocity.x);

        // 速度上限
        if (speedx < this.maxWalkSpeed)
        {
            this.rigid2D.AddForce(transform.right * key * this.walkForce);
        }

        // 隨移動轉向
        if (key != 0)
        {
            transform.localScale = new Vector3(key, 1, 1);
        }

        // 根據角色速度調整動畫速度
        if (this.animator != null)
        {
            if (Mathf.Abs(this.rigid2D.linearVelocity.y) < 0.01f)
            {
                this.animator.speed = speedx / 2.0f;
            }
            else
            {
                this.animator.speed = 1.0f;
            }
        }

        // 跑出畫面就重新開始
        if (transform.position.y < -10f)
        {
            SceneManager.LoadScene("GameScene");
        }
    }

    // 抵達終點
    void OnTriggerEnter2D(Collider2D other)
    {
        SceneManager.LoadScene("ClearScene");
    }
}

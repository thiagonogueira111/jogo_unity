using UnityEngine;

public class ControlePersonagem : MonoBehaviour
{
  private Rigidbody2D rb;
  public float moveSpeed = 5f;
  public float JumpForce = 10f;
  private float moveX;

  public Transform groundCheck;
  public LayerMask groundLayer;

  private bool isGrounded;
  public Transform visual;
  private Animator anim;
  void Start()
  {
    rb = GetComponent<Rigidbody2D>();
    anim = visual.GetComponent<Animator>();
  }
  void Update()

  {
    
    moveX = Input.GetAxisRaw("Horizontal");
   


    isGrounded = Physics2D.OverlapCircle(groundCheck.position,0.1f,groundLayer);
    if (Input.GetButtonDown("Jump")&& isGrounded)
    {
      Jump();
    }
    Move();
  }
  void Move()
  {
    rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
    anim.SetBool("isRunning", Mathf.Abs(moveX) > 0f && isGrounded);
    if(moveX > 0.01f){
      visual.localScale = new Vector3(6f,6f,6f);
    }
    else if(moveX < -0.01f){
      visual.localScale = new Vector3(6f,6f,6f);
    }
  }
  void Jump()
  {
    rb.linearVelocity = new Vector2(rb.linearVelocity.x,JumpForce);
  }
}

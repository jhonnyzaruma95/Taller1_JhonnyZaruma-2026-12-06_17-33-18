using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    private Rigidbody2D rd;

    private bool isGrounded;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rd = GetComponent<Rigidbody2D>();
        
    }

    // Update is called once per frame
    void Update()
    {
        float move = Input.GetAxis("Horizontal");

        rd.linearVelocity = new Vector2(move * moveSpeed, rd.linearVelocity.y);


        //Salto
        
        if(Input.GetButtonDown("Jump") && isGrounded)
        {
            rd.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            isGrounded = false;
        }
        
    }

     // Detectar cuando toca el suelo
     void OnCollisionEnter2D(Collision2D collision){

        if (collision.gameObject.CompareTag("Ground")){
            isGrounded = true;
            
        }
        
    }

    // Detectar cuando deja de tocar el suelo
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}

using UnityEngine;


public class BeanMovement : MonoBehaviour
{

//Variables

    Rigidbody rb;
    float movementSpeed = 6f;
    float jumpForce = 5f;
    [SerializeField] Transform groundCheck;
    [SerializeField] LayerMask ground;
    [SerializeField] AudioSource jumpsound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //in console printed once
        //Debug.Log("Hello from Start");

        //rigidbody variable: rb
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //can use later to see what is going on and when
        //Debug.Log("Hello from update");

        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        rb.linearVelocity = new Vector3(horizontalInput * movementSpeed, rb.linearVelocity.y, verticalInput * movementSpeed);


        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            Jump();
        }
        

    }    



    void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        jumpsound.Play();
    }
    

    //good to check if something is in the radius of something (empty object)
    
    bool IsGrounded()
    {
        return Physics.CheckSphere(groundCheck.position, .1f, ground);
        
    }



}

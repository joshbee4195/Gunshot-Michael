using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;

    public float groundDrag;

    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    bool readyToJump;

    [HideInInspector] public float walkSpeed;
    [HideInInspector] public float sprintSpeed;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;

    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask whatIsGround;
    public bool grounded;

    public Transform orientation;

    float horizontalInput;
    float verticalInput;

    Vector3 moveDirection;

    Rigidbody rb;

    

    public GameObject bullet;
    public Transform firepoint;
    public float fireForce;

    public int fireCount;
    public int fireThresh;
    public int ProjectileCount;


    public bool isPaused;


    public AudioSource[] gunshots;

    public int score;

    public TextMeshProUGUI scoreText;
    public GameObject skengmanText;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        readyToJump = true;

    }

    private void Update()
    {
        // ground check
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.3f, whatIsGround);

        if (!isPaused)
        {
            scoreText.SetText(score.ToString() + " points");
        }

        else
        {
          //  skengmanText.SetActive(true);
            scoreText.SetText(score.ToString() + " points");
        }

            MyInput();
        SpeedControl();

        // handle drag
        if (grounded)
        {
            rb.drag = groundDrag;
        }

        else
        {
            rb.drag = 0;
        }

        fireCount++;

        if (!isPaused)
        {
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                //launch

                if (fireCount > fireThresh)
                {
                   // if (ProjectileCount > 0)
                    {
                        //  GameObject p1 = Instantiate(bullet, firepoint.transform.position, Quaternion.identity);

                        //  p1.GetComponent<Rigidbody>().AddForce(transform.forward * fireForce, ForceMode.Impulse);

                        GameObject p1 = Instantiate(bullet, firepoint.position, firepoint.rotation);

                        p1.GetComponent<Rigidbody>().AddForce(firepoint.forward * fireForce, ForceMode.Impulse);

                        fireCount = 0;

                        ProjectileCount -= 1;

                        gunshots[Random.Range(0, gunshots.Length)].Play();

                        /*
                         * 
                         * epoint's rotation and apply force along its forward
                        GameObject p1 = Instantiate(bullet, firepoint.position, firepoint.rotation);

                        p1.GetComponent<Rigidbody>().AddForce(firepoint.forward * fireForce, ForceMode.Impulse);

                        fireCount = 0;

                        */

                    }
                }
            }
        }


    }


    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
      //      Time.timeScale = 0;

           
        }
    }


    private void FixedUpdate()
    {
        MovePlayer();
    }



    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // when to jump
        if (Input.GetKeyDown(jumpKey) && readyToJump && grounded)
        {
            readyToJump = false;

            Jump();

            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void MovePlayer()
    {
        // calculate movement direction
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        // moveDirection = orientation.right * horizontalInput;


        // on ground
        if (grounded)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);

          
        }

        // in air
        else if (!grounded)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);

            //  Debug.Log("in air");
        }

        
    }

   

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        // limit velocity if needed
        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
        }
    }

    private void Jump()
    {
        // reset y velocity
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }
    private void ResetJump()
    {
        readyToJump = true;
    }


    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "pickup")
        {
            ProjectileCount += 3;

            Destroy(other.gameObject);
        }
    }

}


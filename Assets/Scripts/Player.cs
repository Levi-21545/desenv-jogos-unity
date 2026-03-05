using UnityEngine;

public class Player : Character
{
    private static Player instance;
    public static Player Instance
    {
        get
        {
            if (instance == null)
            {
                instance = GameObject.FindFirstObjectByType<Player>();
            }
            return instance;
        }
    }

    public Rigidbody2D playerRigidBody { get; set; }

    private Vector2 startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        base.Start();

        startPos = transform.position;

        playerRigidBody = GetComponent<Rigidbody2D>();
        
    }

    // Update is called once per frame
    public override void Update()
    {
        
    }

    private void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");
        Debug.Log("Direção do player: " + horizontal);

        HandleMovement(horizontal);
        Flip(horizontal);
    }

    private void HandleMovement(float horizontal)
    {
        playerRigidBody.linearVelocity = new Vector2(horizontal * movementSpeed, playerRigidBody.linearVelocity.y);
    }

    private void Flip(float horizontal)
    {
        if (horizontal > 0 && !facingRight || horizontal < 0 && facingRight)
        {
            base.ChangeDirection();
        }
        else if (horizontal < 0 && facingRight || horizontal > 0 && !facingRight)
        {
            base.ChangeDirection();
        }
    }
}

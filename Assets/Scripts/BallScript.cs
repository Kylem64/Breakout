using System.Runtime.CompilerServices;
using UnityEngine;

public class BallScript : MonoBehaviour
{
    private bool ballIsActive;
    private Vector3 ballPosition;
    // private Vector2 ballInitialForce;
    public GameObject playerObject;
    public int lives;
    private bool gameOver;
    private Rigidbody2D rb;
    public float speed;

    void Awake(){
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       

        // reset the force 
		rb.linearVelocity = Vector3.zero;
        
        // Set to inactive
        ballIsActive = false;
        // Ball position
        ballPosition = transform.position;
        
        // Initialise Variables
        gameOver = false;
        lives = 3;
        speed = 1.5f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.D) == true) { 
            // Check if ball is already in play
            if ((!ballIsActive) && (!gameOver)) {
                initialLaunch(Vector3.right);
            }
        }
        else if (Input.GetKeyDown(KeyCode.A) == true) { 
            // Check if ball is already in play
            if ((!ballIsActive) && (!gameOver)) {
                initialLaunch(Vector3.left);
            }
        }

        if (!ballIsActive && playerObject != null){
            // Get and use the player position
            ballPosition.x = playerObject.transform.position.x;

            // Apply player X position to the ball
            transform.position = ballPosition;
            
        }

    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (ballIsActive) {
            switch (collision.gameObject.name){
                case "bottomWall (1)":
                    ballIsActive = !ballIsActive;
                    ballPosition.x = playerObject.transform.position.x;
                    ballPosition.y = -0.46f;
                    transform.position = ballPosition;
                    lives = (lives - 1);
                    if (lives == 0) {
                        gameOver = true;
                    }
                    break;

                case "Bat":
                    // Get the contact point of the ball 
                    ContactPoint2D contact = collision.GetContact(0);

                    // Get the offset, to decide how much we'll send the ball left or right depending on wher eit hit the bat
                    float offset = contact.point.x - collision.transform.position.x;
                    float batWidth = collision.collider.bounds.size.x / 2f;
                    float normalizedOffset = offset / batWidth;

                    // Add an X direction either going left or right
                    float xDir = (collision.gameObject.name == "Bat") ? 1f : -1f;

                    //Put the calculations together
                    Vector2 newDir = new Vector2(xDir, normalizedOffset).normalized;

                    // Change the linearVelocity so the ball goes in our new direction
                    rb.linearVelocity = newDir * speed;
                    speed += 0.5f;
                    break;

            }
        }
        
        if (ballIsActive && (collision.gameObject.name == "bottomWall (1)")) {
			ballIsActive = !ballIsActive;
			ballPosition.x = playerObject.transform.position.x;
			ballPosition.y = -0.46f;
			transform.position = ballPosition;
            lives = (lives - 1);
            rb.linearVelocity = Vector3.zero;
            if (lives == 0){
                gameOver = true;
            }
		}
    }
    public void initialLaunch(Vector3 launchDirection){
            rb.linearVelocity = Vector3.zero;
            speed = 1.5f;
            float launchAngle = UnityEngine.Random.Range(-20f, 20f);
            Vector3 initialDirection = Quaternion.Euler(0f, 0f, launchAngle) * launchDirection;
            rb.AddForce(initialDirection.normalized * speed, ForceMode2D.Impulse);
            ballIsActive = !ballIsActive;
            speed = 5f;
    }
}
using System.Runtime.CompilerServices;
using UnityEngine;
// https://bdragon1727.itch.io/basic-pixel-health-bar-and-scroll-bar
// https://beamedeighth.itch.io/simplekeys-animated-pixel-keyboard-keys
// https://www.framesprite.com/guides/unity-sprite-sheet
// https://ansimuz.itch.io/parallax-forest
//https://bongseng.itch.io/wip-winter-night-parallax
// https://purrplecat.itch.io/oasis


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
    public FlashUI flashUI;
    public ParticleSystem hitParticles;
    public ParticleSystem DestroyParticles;
    private AudioSource audioSource;
    public AudioClip brickHitSound;
    public AudioClip lifeLossSound;

    void Awake(){
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Set up Audio 
        audioSource = GetComponent<AudioSource>();

        // reset the force 
		rb.linearVelocity = Vector3.zero;
        
        // Set to inactive
        ballIsActive = false;
        // Ball position
        ballPosition = transform.position;
        
        // Initialise Variables
        gameOver = false;
        lives = 3;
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

    void FixedUpdate()
    {
        if(ballIsActive){
            rb.linearVelocity = rb.linearVelocity.normalized * speed;
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (ballIsActive) {
            switch (collision.gameObject.tag){
                case "BottomWall":
                    ballIsActive = !ballIsActive;
                    ballPosition.x = playerObject.transform.position.x;
                    ballPosition.y = -0.46f;
                    transform.position = ballPosition;
                    flashUI.Flash();
                    audioSource.PlayOneShot(lifeLossSound);
                    lives = (lives - 1);
                    if (lives == 0) {
                        gameOver = true;
                    }
                    break;

                case "Bat":
                    // Get the contact point of the ball 
                    ContactPoint2D contact = collision.GetContact(0);
                    ParticleSystem ps = Instantiate(hitParticles, contact.point, Quaternion.identity);
                    ps.Play();

                    // Get the offset, to decide how much we'll send the ball left or right depending on wher eit hit the bat
                    float offset = contact.point.x - collision.transform.position.x;
                    float batWidth = collision.collider.bounds.size.x / 2f;
                    float normalizedOffset = offset / batWidth;

                    //Put the calculations together
                    Vector2 newDir = new Vector2(normalizedOffset * 2f, 1f).normalized;
                    // Change the linearVelocity so the ball goes in our new direction
                    rb.linearVelocity = newDir * speed;
                    break;

                case "Brick":
                    Destroy(collision.gameObject);
                    audioSource.PlayOneShot(brickHitSound);
                    ParticleSystem ps2 = Instantiate(DestroyParticles, collision.transform.position, Quaternion.identity);
                    ps2.Play();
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
            float launchAngle = 0f;
            
            if (launchDirection == Vector3.left) // or launchDirection.x < 0f
            {
                // Rotates Vector3.down toward the left
                launchAngle = UnityEngine.Random.Range(-45f, -15f);
            }
            else if (launchDirection == Vector3.right) // or launchDirection.x > 0f
            {
                // Rotates Vector3.down toward the right
                launchAngle = UnityEngine.Random.Range(15f, 45f);
            }
            else
            {
                // Random downward cone if launchDirection is zero or straight down
                launchAngle = UnityEngine.Random.Range(-45f, 45f);
            }
            Vector3 initialDirection = Quaternion.Euler(0f, 0f, launchAngle) * launchDirection;
            rb.AddForce(initialDirection.normalized * speed, ForceMode2D.Impulse);
            ballIsActive = !ballIsActive;
    }
}
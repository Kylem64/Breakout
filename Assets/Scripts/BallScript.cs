using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

// https://beamedeighth.itch.io/simplekeys-animated-pixel-keyboard-keys
// https://www.framesprite.com/guides/unity-sprite-sheet
// https://ansimuz.itch.io/parallax-forest
// https://bongseng.itch.io/wip-winter-night-parallax
// https://purrplecat.itch.io/oasis
// https://reodesuxz.itch.io/free-pixel-ocean-shells-sea-life-icons-32x32
// https://nerijs.itch.io/pvfx-foundry
// https://kyle-merckx.itch.io/game-over-music-free
// https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/waitforseconds
// https://www.myinstants.com/en/instant/danger-alarm-sound-effect-meme-98361/
// https://stackoverflow.com/questions/32321950/make-text-appear-for-5-seconds-in-unity
// https://discussions.unity.com/t/how-do-i-make-a-change-a-volume-with-a-slider/154975
// https://docs.unity3d.com/2018.2/Documentation/ScriptReference/UI.Slider.html


public class BallScript : MonoBehaviour
{
    // Code Variables
    private bool ballIsActive;
    private Vector3 ballPosition;
    public int lives;
    private bool gameOver;
    private Rigidbody2D rb;
    public float speed;
    private int score;

    // Game Objects
    public GameObject playerObject;
    public FlashUI flashUI;
    public ParticleSystem hitParticles;
    public ParticleSystem destroyParticles;
    private AudioSource audioSource;
    public AudioClip brickHitSound;
    public AudioClip lifeLossSound;
    public AudioClip alarmSound;
    public GameObject live1;
    public GameObject live2;
    public GameObject live3;
    public TMPro.TextMeshProUGUI scoreText;


    void Awake(){
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Set up Audio 
        audioSource = GetComponent<AudioSource>();
        audioSource.PlayOneShot(alarmSound);
        flashUI.Flash(6);

        // reset the force 
		rb.linearVelocity = Vector3.zero;
        
        // Set to inactive
        ballIsActive = false;
        // Ball position
        ballPosition = transform.position;
        
        // Initialise Variables
        gameOver = false;
        lives = 3;
        score = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.D) == true) { 
            // Check if ball is already in play
            if ((!ballIsActive) && (!gameOver)) {
                InitialLaunch(Vector3.right);
            }
        }

        else if (Input.GetKeyDown(KeyCode.A) == true) { 
            // Check if ball is already in play
            if ((!ballIsActive) && (!gameOver)) {
                InitialLaunch(Vector3.left);
            }
        }

        if (!ballIsActive && playerObject != null){
            // Get and use the player position
            ballPosition.x = playerObject.transform.position.x;

            // Apply player X position to the ball
            transform.position = ballPosition;
        }

        // End game when all bricks are destroyed
        if(score == 400){
                SceneManager.LoadScene("Win");
            }
            

    }

    void FixedUpdate()
    {
        // Keep speed consistent
        if(ballIsActive){
            rb.linearVelocity = rb.linearVelocity.normalized * speed;
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (ballIsActive) {
            switch (collision.gameObject.tag){
                case "BottomWall":
                    // Bring ball back to above the bat ready to start again
                    ballIsActive = !ballIsActive;
                    ballPosition.x = playerObject.transform.position.x;
                    ballPosition.y = -0.46f;
                    transform.position = ballPosition;
                    
                    // Flash screen red and play life lost sound
                    flashUI.Flash(1);
                    audioSource.PlayOneShot(lifeLossSound);

                    // Countdown lives and destroy relevant life UI
                    lives = (lives - 1);
                    switch (lives){
                        case 2:
                            Destroy(live3);
                            break;
                        
                        case 1:
                            Destroy(live2);
                            break;
            
                        case 0:
                            Destroy(live1);
                            gameOver = true;
                            SceneManager.LoadScene("GameOver");
                            break;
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
                    // Destroy brick and play effects
                    Destroy(collision.gameObject);
                    audioSource.PlayOneShot(brickHitSound);
                    ParticleSystem ps2 = Instantiate(destroyParticles, collision.transform.position, Quaternion.identity);
                    ps2.Play();

                    // Add to score and converting to string when calling setscore method
                    score += 10;
                    setScore(score.ToString());
                    break;


            }
        }   
    }
    public void InitialLaunch(Vector3 launchDirection)
    {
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
                // Failsafe incase directions fail somehow
                launchAngle = UnityEngine.Random.Range(-45f, 45f);
            }
            Vector3 initialDirection = Quaternion.Euler(0f, 0f, launchAngle) * launchDirection;
            rb.AddForce(initialDirection.normalized * speed, ForceMode2D.Impulse);
            ballIsActive = !ballIsActive;
    }

    public void setScore(string val)
    {
        scoreText.text = val;
    }
}
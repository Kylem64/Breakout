using System.Runtime.CompilerServices;
using UnityEngine;

public class BallScript : MonoBehaviour
{
    private bool ballIsActive;
    private Vector3 ballPosition;
    private Vector2 ballInitialForce;
    public GameObject playerObject;
    public int lives;
    private bool gameOver;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // reset the force 
		GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;
        

        // Create force 
        ballInitialForce = new Vector2(50.0f, 50.0f);

        // Set to inactive
        ballIsActive = false;

        // Ball position
        ballPosition = transform.position;
        
        gameOver = false;
        lives = 3;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true) { 
            // Check if ball is already in play
            if ((!ballIsActive) && (!gameOver)) {
                // If not applies initial force to the ball and sets as active
                GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;
                GetComponent<Rigidbody2D>().AddForce(ballInitialForce);
                ballIsActive = !ballIsActive;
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
        if (ballIsActive && (collision.gameObject.name == "bottomWall (1)")) {
			ballIsActive = !ballIsActive;
			ballPosition.x = playerObject.transform.position.x;
			ballPosition.y = 3.15f;
			transform.position = ballPosition;
            lives = (lives - 1);
            if (lives == 0){
                gameOver = true;
            }
		}
    }
}

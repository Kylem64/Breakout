using UnityEngine;


public class BatBehaviour : MonoBehaviour
{
    private float speed = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.LeftArrow) && (transform.localPosition.x > -6.6) ) {
            transform.localPosition += Vector3.left * speed * Time.deltaTime;
        } else if (Input.GetKey(KeyCode.RightArrow) && (transform.localPosition.x < 6.6)) {
            transform.localPosition += Vector3.right * speed * Time.deltaTime;

        }
    }
}

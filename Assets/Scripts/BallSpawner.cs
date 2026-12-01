using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    private int width = 10;
    private int height = 5;
    public GameObject brickPrefab;
    private GameObject brickClone;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        createBricks();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void createBricks()
    {
        Vector3 spawnObjectPos = transform.position;
        for (float x = 0f; x < width; x++)
        {
            for (float y = 0f; y < height; y++)
            {
                brickClone = Instantiate(brickPrefab, transform);
                brickClone.transform.position = new Vector3(spawnObjectPos.x + (x * 1.5f), spawnObjectPos.y + (y * 1f), spawnObjectPos.z);
            }
        }
    }
}

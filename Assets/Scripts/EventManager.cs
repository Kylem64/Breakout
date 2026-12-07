using UnityEngine;
using UnityEngine.UI;

public class BallSpawner : MonoBehaviour
{
    private int width = 10;
    private int height = 4;
    public GameObject brickPrefab;
    private GameObject brickClone;
    public Canvas canvasText1;
    public Canvas pauseMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateBricks();
        pauseMenu.enabled = false;

        // After 5 seconds text dissapears
        Invoke("DisableText", 5f);
    }

    void Update(){
        if(Input.GetKeyDown(KeyCode.Return)){
            togglePause();
        }
    }

    void CreateBricks()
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

    void DisableText()
    { 
        canvasText1.enabled = false; 
    }    

    void togglePause()
	{
		if(Time.timeScale == 0f)
		{
			Time.timeScale = 1f;
            pauseMenu.enabled = false;
		}

		else
		{
			Time.timeScale = 0f;
            pauseMenu.enabled = true;
		}
	}

}

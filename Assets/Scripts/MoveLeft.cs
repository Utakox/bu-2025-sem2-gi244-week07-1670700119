using UnityEngine;

// MoveLeft now listens for a GameOver event to stop Update polling.
public class MoveLeft : MonoBehaviour
{
    public float speed = 10f;

    void OnEnable()
    {
        PlayerController.OnGameOver += HandleGameOver;
    }

    void OnDisable()
    {
        PlayerController.OnGameOver -= HandleGameOver;
    }

    private void HandleGameOver()
    {
        enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
        transform.Translate(speed * Time.deltaTime * Vector3.left);
    }
}

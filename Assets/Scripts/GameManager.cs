using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public BombController red, blue;
    public GameObject marker;
    BombController active;

    public BombController Active => active;

    void Start() { Select(red); }

    void Select(BombController b)
    {
        red.isActive = false;
        blue.isActive = false;
        active = b;
        b.isActive = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab)) Select(active == red ? blue : red);
        if (Input.GetKeyDown(KeyCode.R)) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        if (marker != null && active != null)
            marker.transform.position = active.transform.position + Vector3.up * 1.2f;
    }
}
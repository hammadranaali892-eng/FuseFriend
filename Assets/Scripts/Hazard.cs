using UnityEngine;
using UnityEngine.SceneManagement;

public class Hazard : MonoBehaviour
{
    bool triggered;

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (other.GetComponent<BombController>() == null) return;

        triggered = true;
        Debug.Log("Bomb hit a hazard! Restarting...");
        Invoke(nameof(Restart), 0.4f);
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
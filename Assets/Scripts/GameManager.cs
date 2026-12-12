using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public BombController red, blue, big;
    public GameObject marker;

    [Header("Merge")]
    public float mergeDistance = 2.5f;

    BombController active;
    bool merged;
    Vector3 bigScale;

    public BombController Active => active;
    public bool Merged => merged;

    void Start()
    {
        bigScale = big.transform.localScale;
        big.gameObject.SetActive(false);
        Select(red);
    }

    void Select(BombController b)
    {
        red.isActive = false;
        blue.isActive = false;
        big.isActive = false;
        active = b;
        b.isActive = true;
    }

    bool CloseEnough()
    {
        return Vector3.Distance(red.transform.position, blue.transform.position) <= mergeDistance;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        if (!merged)
        {
            if (Input.GetKeyDown(KeyCode.Tab)) Select(active == red ? blue : red);
            if (Input.GetKeyDown(KeyCode.F) && CloseEnough()) Merge();
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.F)) Split();
        }

        if (marker != null && active != null)
            marker.transform.position = active.transform.position + Vector3.up * 1.4f;
    }

    void Merge()
    {
        Vector3 mid = (red.transform.position + blue.transform.position) / 2f + Vector3.up * 0.3f;

        red.gameObject.SetActive(false);
        blue.gameObject.SetActive(false);

        big.transform.position = mid;
        big.gameObject.SetActive(true);
        big.Velocity = Vector3.zero;

        merged = true;
        Select(big);
        StartCoroutine(Pop(big.transform));
    }

    void Split()
    {
        Vector3 p = big.transform.position;
        big.gameObject.SetActive(false);

        red.transform.position = p + Vector3.left * 0.8f;
        blue.transform.position = p + Vector3.right * 0.8f;
        red.gameObject.SetActive(true);
        blue.gameObject.SetActive(true);
        red.Velocity = Vector3.zero;
        blue.Velocity = Vector3.zero;

        merged = false;
        Select(red);
        StartCoroutine(Pop(red.transform));
        StartCoroutine(Pop(blue.transform));
    }

    // Small "squish" animation so the merge feels cute, not instant
    IEnumerator Pop(Transform t)
    {
        Vector3 target = t == big.transform ? bigScale : Vector3.one;
        float time = 0f, dur = 0.25f;
        while (time < dur)
        {
            time += Time.deltaTime;
            float k = time / dur;
            float s = 1f + Mathf.Sin(k * Mathf.PI) * 0.35f; // grows then settles
            t.localScale = target * Mathf.Lerp(0.4f, 1f, k) * s;
            yield return null;
        }
        t.localScale = target;
    }

    // Temporary hint text. We replace this with proper UI in Stage 8.
    void OnGUI()
    {
        string msg = null;
        if (!merged && CloseEnough()) msg = "Press F to merge";
        else if (merged) msg = "Press F to split";
        if (msg == null) return;

        GUIStyle s = new GUIStyle(GUI.skin.label);
        s.fontSize = 28;
        s.fontStyle = FontStyle.Bold;
        s.alignment = TextAnchor.MiddleCenter;
        s.normal.textColor = Color.white;
        GUI.Label(new Rect(0, 20, Screen.width, 50), msg, s);
    }
}
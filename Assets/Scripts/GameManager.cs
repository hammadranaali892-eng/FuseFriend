using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public BombController red, blue, big;
    public GameObject marker;
    public CameraFollow cam;

    [Header("Merge")]
    public float mergeDistance = 2.5f;

    [Header("Explosion")]
    public float fuseTime = 2f;
    public float launchForce = 12f;
    public float launchAngle = 45f;
    public float blastRadius = 3f;

    BombController active;
    bool merged, fuseLit;
    float fuseLeft;
    int explosions;
    Vector3 bigScale;
    Color bigColor;
    LineRenderer arc;
    Coroutine fuseRoutine;
    string status;
    float statusTime;

    public BombController Active => active;
    public bool Merged => merged;
    public bool FuseLit => fuseLit;
    public int Explosions => explosions;

    void Start()
    {
        bigScale = big.transform.localScale;
        bigColor = big.GetComponent<Renderer>().material.color;
        big.gameObject.SetActive(false);
        Select(red);
        BuildArc();
    }

    void BuildArc()
    {
        arc = gameObject.AddComponent<LineRenderer>();
        arc.material = new Material(Shader.Find("Sprites/Default"));
        arc.startColor = new Color(1f, 0.95f, 0.6f, 0.9f);
        arc.endColor = new Color(1f, 0.95f, 0.6f, 0f);
        arc.startWidth = 0.12f;
        arc.endWidth = 0.05f;
        arc.positionCount = 0;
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

    public void ShowMessage(string m, float seconds)
    {
        status = m;
        statusTime = seconds;
    }

    void Update()
    {
        if (statusTime > 0f) statusTime -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.R))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        if (!merged)
        {
            if (Input.GetKeyDown(KeyCode.Tab)) Select(active == red ? blue : red);
            if (Input.GetKeyDown(KeyCode.F) && CloseEnough()) Merge();
        }
        else if (!fuseLit)
        {
            if (Input.GetKeyDown(KeyCode.F)) Split(big.transform.position);
            if (Input.GetKeyDown(KeyCode.Space)) fuseRoutine = StartCoroutine(LightFuse());
            if (Input.GetKey(KeyCode.W)) launchAngle = Mathf.Min(85f, launchAngle + 60f * Time.deltaTime);
            if (Input.GetKey(KeyCode.S)) launchAngle = Mathf.Max(5f, launchAngle - 60f * Time.deltaTime);
        }

        if (marker != null && active != null)
            marker.transform.position = active.transform.position + Vector3.up * 1.4f;

        DrawArc();
    }

    void DrawArc()
    {
        if (!merged)
        {
            arc.positionCount = 0;
            return;
        }

        float a = launchAngle * Mathf.Deg2Rad;
        Vector3 v = new Vector3(Mathf.Cos(a) * big.Facing, Mathf.Sin(a), 0f) * launchForce;
        Vector3 p0 = big.transform.position;

        int n = 30;
        arc.positionCount = n;
        for (int i = 0; i < n; i++)
        {
            float t = i * 0.08f;
            arc.SetPosition(i, p0 + v * t + 0.5f * Physics.gravity * t * t);
        }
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

    void Split(Vector3 p)
    {
        big.gameObject.SetActive(false);

        red.transform.position = p + Vector3.left * 0.8f + Vector3.up * 0.3f;
        blue.transform.position = p + Vector3.right * 0.8f + Vector3.up * 0.3f;
        red.gameObject.SetActive(true);
        blue.gameObject.SetActive(true);
        red.Velocity = Vector3.zero;
        blue.Velocity = Vector3.zero;

        merged = false;
        fuseLit = false;
        Select(red);
        StartCoroutine(Pop(red.transform));
        StartCoroutine(Pop(blue.transform));
    }

    IEnumerator LightFuse()
    {
        fuseLit = true;
        big.isActive = false;
        fuseLeft = fuseTime;

        Renderer r = big.GetComponent<Renderer>();
        float t = 0f;

        while (fuseLeft > 0f)
        {
            fuseLeft -= Time.deltaTime;
            t += Time.deltaTime * (6f + (1f - fuseLeft / fuseTime) * 18f);
            r.material.color = Color.Lerp(bigColor, Color.white, (Mathf.Sin(t) + 1f) * 0.5f);
            yield return null;
        }

        r.material.color = bigColor;
        Explode();
    }

    // Called by Water when the burning bomb touches it
    public void Extinguish()
    {
        if (!fuseLit) return;

        if (fuseRoutine != null) StopCoroutine(fuseRoutine);
        fuseLit = false;
        fuseLeft = 0f;

        big.GetComponent<Renderer>().material.color = bigColor;
        big.isActive = true;

        ShowMessage("The water put out the fuse!", 2f);
    }

    void Explode()
    {
        explosions++;

        Vector3 p = big.transform.position;
        float dir = big.Facing;

        Split(p);

        float a = launchAngle * Mathf.Deg2Rad;
        Vector3 launch = new Vector3(Mathf.Cos(a) * dir, Mathf.Sin(a), 0f) * launchForce;
        red.Launch(launch);
        blue.Launch(launch);

        foreach (Collider c in Physics.OverlapSphere(p, blastRadius, ~0, QueryTriggerInteraction.Ignore))
        {
            BreakableWall w = c.GetComponentInParent<BreakableWall>();
            if (w != null)
            {
                Debug.Log("Broke wall: " + w.name);
                Destroy(w.gameObject);
            }
        }

        if (cam != null) cam.Shake(0.6f, 0.5f);
    }

    IEnumerator Pop(Transform t)
    {
        Vector3 target = t == big.transform ? bigScale : Vector3.one;
        float time = 0f, dur = 0.25f;
        while (time < dur)
        {
            time += Time.deltaTime;
            float k = time / dur;
            float s = 1f + Mathf.Sin(k * Mathf.PI) * 0.35f;
            t.localScale = target * Mathf.Lerp(0.4f, 1f, k) * s;
            yield return null;
        }
        t.localScale = target;
    }

    void OnDrawGizmos()
    {
        if (big != null && big.gameObject.activeInHierarchy)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(big.transform.position, blastRadius);
        }
    }

    // Temporary text. We replace this with proper UI in Stage 8.
    void OnGUI()
    {
        string msg = null;
        if (fuseLit) msg = "Fuse: " + Mathf.Max(0f, fuseLeft).ToString("0.0") + "s";
        else if (merged) msg = "Angle " + Mathf.RoundToInt(launchAngle) + "  |  W/S aim  |  Space: light fuse  |  F: split";
        else if (CloseEnough()) msg = "Press F to merge";

        GUIStyle s = new GUIStyle(GUI.skin.label);
        s.fontSize = 26;
        s.fontStyle = FontStyle.Bold;
        s.alignment = TextAnchor.MiddleCenter;
        s.normal.textColor = Color.white;

        if (msg != null) GUI.Label(new Rect(0, 20, Screen.width, 50), msg, s);

        if (statusTime > 0f)
            GUI.Label(new Rect(0, 110, Screen.width, 50), status, s);

        s.fontSize = 20;
        s.alignment = TextAnchor.UpperRight;
        GUI.Label(new Rect(0, 70, Screen.width - 20, 40), "Explosions: " + explosions, s);
    }
}
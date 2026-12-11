using UnityEngine;

public class FlagZone : MonoBehaviour
{
    public BombController red, blue;
    public Renderer cloth;
    public Material redMat, goldMat;

    bool redIn, blueIn;
    public bool Won { get; private set; }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == red.gameObject) redIn = true;
        if (other.gameObject == blue.gameObject) blueIn = true;
        Check();
    }

    void OnTriggerExit(Collider other)
    {
        if (Won) return;
        if (other.gameObject == red.gameObject) redIn = false;
        if (other.gameObject == blue.gameObject) blueIn = false;
    }

    void Check()
    {
        if (redIn && blueIn && !Won)
        {
            Won = true;
            if (cloth != null && goldMat != null) cloth.material = goldMat;
            Debug.Log("LEVEL COMPLETE!");
        }
    }

    // Temporary message. We replace this with a proper UI in Stage 8.
    void OnGUI()
    {
        if (!Won) return;
        GUIStyle s = new GUIStyle(GUI.skin.label);
        s.fontSize = 48;
        s.fontStyle = FontStyle.Bold;
        s.alignment = TextAnchor.MiddleCenter;
        s.normal.textColor = Color.white;
        GUI.Label(new Rect(0, Screen.height * 0.25f, Screen.width, 100), "LEVEL COMPLETE!", s);
        s.fontSize = 24;
        GUI.Label(new Rect(0, Screen.height * 0.25f + 70, Screen.width, 50), "Press R to restart", s);
    }
}
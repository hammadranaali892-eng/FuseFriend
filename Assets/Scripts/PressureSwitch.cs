using UnityEngine;

public enum SwitchColor { Red, Blue }

public class PressureSwitch : MonoBehaviour
{
    public SwitchColor color = SwitchColor.Red;
    public bool Pressed { get; private set; }

    GameManager gm;
    Renderer rend;
    Color baseColor;
    Vector3 startPos;
    Bounds sensor;
    float amount;

    void Start()
    {
        gm = FindFirstObjectByType<GameManager>();
        rend = GetComponent<Renderer>();

        baseColor = color == SwitchColor.Red
            ? new Color(0.91f, 0.32f, 0.29f)
            : new Color(0.25f, 0.40f, 0.95f);

        startPos = transform.position;
        Vector3 size = new Vector3(transform.lossyScale.x, 0.8f, 2f);
        sensor = new Bounds(startPos + Vector3.up * (transform.lossyScale.y / 2f + 0.3f), size);
    }

    bool Touching(BombController b)
    {
        if (b == null || !b.gameObject.activeInHierarchy) return false;
        return b.GetComponent<Collider>().bounds.Intersects(sensor);
    }

    void Update()
    {
        bool red = Touching(gm.red);
        bool blue = Touching(gm.blue);
        bool big = Touching(gm.big);

        // the merged bomb is heavy enough to press any switch
        Pressed = big || (color == SwitchColor.Red ? red : blue);

        // the plate sinks and brightens when pressed
        amount = Mathf.MoveTowards(amount, Pressed ? 1f : 0f, 8f * Time.deltaTime);
        transform.position = startPos + Vector3.down * 0.08f * amount;
        rend.material.color = Color.Lerp(baseColor, Color.white, amount * 0.5f);
    }
}
using UnityEngine;

// Membuat model 3D sederhana dari kubus.
public static class ShapeFactory
{
    public static GameObject Box(Transform parent, Vector3 pos, Vector3 size, Color color, bool solid = false)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().material.color = color;
        if (!solid)
        {
            var col = go.GetComponent<Collider>();
            col.enabled = false;
            Object.Destroy(col);
        }
        return go;
    }

    public static GameObject Humanoid(string name, Color skin, Color shirt, bool zombie)
    {
        var root = new GameObject(name);
        Transform t = root.transform;
        Box(t, new Vector3(0, 1f, 0), new Vector3(0.6f, 0.7f, 0.35f), shirt);
        Box(t, new Vector3(0, 1.6f, 0), Vector3.one * 0.45f, skin);
        for (int x = -1; x <= 1; x += 2)
        {
            Box(t, new Vector3(x * 0.16f, 0.33f, 0), new Vector3(0.22f, 0.66f, 0.22f), Color.blue * 0.5f);
            Vector3 armPos = zombie ? new Vector3(x * 0.4f, 1.2f, 0.3f) : new Vector3(x * 0.4f, 1f, 0);
            Vector3 armSize = zombie ? new Vector3(0.18f, 0.18f, 0.7f) : new Vector3(0.18f, 0.7f, 0.18f);
            Box(t, armPos, armSize, skin);
            Box(t, new Vector3(x * 0.1f, 1.65f, 0.23f), Vector3.one * 0.08f, zombie ? Color.red : Color.black);
        }
        return root;
    }
}

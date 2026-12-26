using System.Collections.Generic;
using UnityEngine;

// Membuat jalan kota tanpa akhir beserta manusia dan rintangan.
public class LevelSpawner : MonoBehaviour
{
    const float Length = 20f;
    readonly Queue<GameObject> segments = new Queue<GameObject>();
    Transform player;
    int next = -1;

    public void Init(Transform target) { player = target; Update(); }

    void Update()
    {
        if (player == null) return;
        while (next * Length < player.position.z + 100f) Spawn(next++);
        while (segments.Peek().transform.position.z < player.position.z - 40f) Destroy(segments.Dequeue());
    }

    void Spawn(int index)
    {
        var seg = new GameObject("Segment " + index);
        seg.transform.SetParent(transform);
        seg.transform.position = new Vector3(0, 0, index * Length);
        segments.Enqueue(seg);
        Transform s = seg.transform;

        ShapeFactory.Box(s, new Vector3(0, -0.5f, 10), new Vector3(10, 1, Length), new Color(0.2f, 0.2f, 0.23f), true);
        for (int side = -1; side <= 1; side += 2)
        {
            ShapeFactory.Box(s, new Vector3(side * 6.5f, -0.4f, 10), new Vector3(3, 1, Length), Color.gray);
            for (int i = 0; i < 2; i++)
            {
                float h = Random.Range(4f, 11f);
                var color = Color.HSVToRGB(Random.value, 0.45f, 0.9f);
                ShapeFactory.Box(s, new Vector3(side * 11, h / 2, 5 + i * 10), new Vector3(5, h, 8), color);
            }
        }
        for (int i = 0; i < 4; i++)
            for (int x = -1; x <= 1; x += 2)
                ShapeFactory.Box(s, new Vector3(x * 1.6f, 0.01f, 2 + i * 5), new Vector3(0.15f, 0.02f, 2), Color.white);

        if (index < 1) return; // area awal dibuat aman

        // Satu jalur berisi rintangan, jalur lain bisa berisi manusia.
        int blocked = Random.Range(0, 3);
        for (int lane = 0; lane < 3; lane++)
        {
            float x = (lane - 1) * 3f;
            if (lane == blocked) SpawnObstacle(s, new Vector3(x, 0, 14));
            else if (Random.value < 0.7f) SpawnHuman(s, new Vector3(x, 0, Random.Range(3f, 8f)));
        }
    }

    void SpawnHuman(Transform parent, Vector3 pos)
    {
        var h = ShapeFactory.Humanoid("Human", new Color(1f, 0.75f, 0.55f), Random.ColorHSV(0, 1, 0.8f, 1, 0.9f, 1), false);
        h.transform.SetParent(parent, false);
        h.transform.localPosition = pos;
        h.transform.localRotation = Quaternion.Euler(0, 180, 0);
        AddTrigger(h, new Vector3(0, 1, 0), new Vector3(1.2f, 2, 1));
        h.AddComponent<HumanCollectible>();
    }

    void SpawnObstacle(Transform parent, Vector3 pos)
    {
        int type = Random.Range(0, 3);
        var o = new GameObject(type == 0 ? "Car" : type == 1 ? "Barrier" : "Hole");
        o.transform.SetParent(parent, false);
        o.transform.localPosition = pos;
        Transform t = o.transform;
        var obstacle = o.AddComponent<Obstacle>();

        if (type == 0)
        {
            ShapeFactory.Box(t, new Vector3(0, 0.5f, 0), new Vector3(1.8f, 0.6f, 2.6f), Color.red);
            ShapeFactory.Box(t, new Vector3(0, 0.98f, 0), new Vector3(1.6f, 0.4f, 1.3f), new Color(0.6f, 0.85f, 1f));
            for (int x = -1; x <= 1; x += 2)
                for (int z = -1; z <= 1; z += 2)
                    ShapeFactory.Box(t, new Vector3(x * 0.9f, 0.25f, z * 0.8f), new Vector3(0.25f, 0.5f, 0.5f), Color.black);
            AddTrigger(o, new Vector3(0, 0.6f, 0), new Vector3(1.8f, 1.2f, 2.6f));
            obstacle.damage = 2;
        }
        else if (type == 1)
        {
            for (int i = 0; i < 5; i++)
                ShapeFactory.Box(t, new Vector3(-0.8f + i * 0.4f, 0.7f, 0), new Vector3(0.4f, 0.5f, 0.3f), i % 2 == 0 ? Color.yellow : Color.black);
            ShapeFactory.Box(t, new Vector3(-0.8f, 0.25f, 0), new Vector3(0.2f, 0.5f, 0.4f), Color.white);
            ShapeFactory.Box(t, new Vector3(0.8f, 0.25f, 0), new Vector3(0.2f, 0.5f, 0.4f), Color.white);
            AddTrigger(o, new Vector3(0, 0.5f, 0), new Vector3(2, 1, 0.4f));
            obstacle.damage = 1;
        }
        else
        {
            ShapeFactory.Box(t, new Vector3(0, 0.02f, 0), new Vector3(2.4f, 0.04f, 3), Color.black);
            AddTrigger(o, new Vector3(0, 0.1f, 0), new Vector3(1.8f, 0.2f, 2.2f));
            obstacle.damage = 3;
        }
    }

    void AddTrigger(GameObject go, Vector3 center, Vector3 size)
    {
        var box = go.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.center = center;
        box.size = size;
    }
}

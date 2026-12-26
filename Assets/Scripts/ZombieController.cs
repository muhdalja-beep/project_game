using System.Collections.Generic;
using UnityEngine;

// Mengatur jumlah dan formasi kelompok zombie.
public class ZombieController : MonoBehaviour
{
    const int MaxVisible = 30; // batas model agar game tetap ringan
    readonly List<Transform> models = new List<Transform>();
    Transform parent;
    public int Count { get; private set; }

    public void Init(Transform worldRoot, int start)
    {
        parent = worldRoot;
        Add(start);
    }

    public void Add(int amount) { Count += amount; Refresh(); }
    public void Remove(int amount) { Count = Mathf.Max(0, Count - amount); Refresh(); }

    void Refresh()
    {
        int target = Mathf.Min(Count, MaxVisible);
        while (models.Count < target)
        {
            var z = ShapeFactory.Humanoid("Zombie", new Color(0.35f, 0.7f, 0.25f), new Color(0.35f, 0.2f, 0.5f), true);
            z.transform.SetParent(parent);
            z.transform.position = transform.position + Offset(models.Count);
            models.Add(z.transform);
        }
        while (models.Count > target)
        {
            Destroy(models[models.Count - 1].gameObject);
            models.RemoveAt(models.Count - 1);
        }
    }

    Vector3 Offset(int i)
    {
        if (i == 0) return Vector3.zero;
        int row = (i + 2) / 3;
        int column = (i - 1) % 3 - 1;
        return new Vector3(column * 0.9f, 0, -row * 0.8f);
    }

    void LateUpdate()
    {
        for (int i = 0; i < models.Count; i++)
        {
            Vector3 goal = transform.position + Offset(i);
            Vector3 p = models[i].position;
            float t = 1f - Mathf.Exp(-(20f - Mathf.Min(i, 14)) * Time.deltaTime);
            p.x = Mathf.Lerp(p.x, goal.x, t);
            p.y = Mathf.Lerp(p.y, goal.y, t);
            p.z = goal.z;
            models[i].position = p;
        }
    }
}

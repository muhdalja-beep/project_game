using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public int damage = 1;
    bool used;

    void OnTriggerEnter(Collider other)
    {
        if (used || GameManager.Instance.State != GameState.Playing) return;
        if (other.GetComponent<PlayerMovement>() == null) return;
        used = true;
        GameManager.Instance.HitObstacle(damage);
    }
}

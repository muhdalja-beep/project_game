using UnityEngine;

public class HumanCollectible : MonoBehaviour
{
    bool collected;

    void OnTriggerEnter(Collider other)
    {
        if (collected || GameManager.Instance.State != GameState.Playing) return;
        if (other.GetComponent<PlayerMovement>() == null) return;
        collected = true;
        GameManager.Instance.CollectHuman(); // manusia berubah jadi zombie
        gameObject.SetActive(false);
    }
}

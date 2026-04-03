// CollectibleSpawner.cs
using UnityEngine;

public class CollectibleSpawner : MonoBehaviour
{
    private GameObject[] collectibles;
    private GameObject current;

    void Start()
    {
        // находим все коллектиблы на сцене
        collectibles = GameObject.FindGameObjectsWithTag("collectibles");
        
        // отключаем все
        foreach (var c in collectibles)
            c.SetActive(false);

        ShowNext();
    }

    void Update()
    {
        if (current == null || !current.activeInHierarchy)
            ShowNext();
    }

    private void ShowNext()
    {
        if (collectibles.Length == 0) return;

        GameObject next = collectibles[Random.Range(0, collectibles.Length)];
        next.SetActive(true);
        current = next;
    }
}
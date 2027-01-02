using UnityEngine;
using System.Collections;

public class PrefabRandomizer : MonoBehaviour
{
    public GameObject prefab;
    public float respawnTime = 1.0f;
    private Vector2 offScreen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offScreen = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
        StartCoroutine(instantiatePrefab());
    }

    private void spawnPrefab()
    {
        GameObject a = Instantiate(prefab) as GameObject;
        a.transform.position = new Vector2(offScreen.x * -2, Random.Range(-offScreen.y, offScreen.y));
    }

    IEnumerator instantiatePrefab()
    {
        while (true)
        {
            yield return new WaitForSeconds(respawnTime);
            spawnPrefab();
        }
    }
}

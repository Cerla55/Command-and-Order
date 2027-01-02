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
        offScreen = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
        StartCoroutine(instantiatePrefab());
    }

    private void spawnPrefab()
    {
        GameObject a = Instantiate(prefab) as GameObject;
        float randomX = Random.Range(-offScreen.x, offScreen.x);
        a.transform.position = new Vector2(randomX, -offScreen.y * 1.5f) ;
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

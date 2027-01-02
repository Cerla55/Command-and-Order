using UnityEngine;

public class PrefabBoundary : MonoBehaviour
{
    [SerializeField] public float speed = 10f;
    private Rigidbody2D rigidbody;
    private Vector2 offScreen;
    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        offScreen = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
    }
    void Update()
    {
        //|| transform.position.x < offScreen.x * 2
        if (transform.position.y < offScreen.y * 2)
        {
            Destroy(this.gameObject);
        }
    }
}

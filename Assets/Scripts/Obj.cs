using UnityEngine;
using UnityEngine.EventSystems;

public class Obj : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log($"{name}");
        Destroy(gameObject);
        Score.Value += 1;
    }
}

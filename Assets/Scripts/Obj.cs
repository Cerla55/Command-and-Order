using UnityEngine;
using UnityEngine.EventSystems;

public class Obj : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log($"{name}");
        Destroy(gameObject);
        Score.Value += 1;
    }
}

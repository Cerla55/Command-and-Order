using TMPro;
using UnityEngine;

public class ScoreText : MonoBehaviour
{
    [SerializeField] TMP_Text label;

    void Update()
    {
        label.text = $"Score: {Score.Value}";
    }
}

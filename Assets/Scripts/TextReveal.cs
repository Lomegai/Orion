using TMPro;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(TMP_Text))]
public class TextReveal : MonoBehaviour
{
    [Range(0f, 1f)] public float reveal = 1f;   // это поле и анимируется в Timeline

    TMP_Text text;

    void LateUpdate()
    {
        if (text == null) text = GetComponent<TMP_Text>();
        text.ForceMeshUpdate();
        text.maxVisibleCharacters = Mathf.RoundToInt(reveal * text.textInfo.characterCount);
    }
}
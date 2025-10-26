using UnityEngine;
using TMPro;
using System.Collections;

public class Typewriter3 : MonoBehaviour  // 类名唯一，避免重复
{
    [SerializeField] private TextMeshProUGUI textUI;  // 拖 NarrativeText3
    [SerializeField] private string fullText = "Oliver saw that the stream was blocking the way and used a tree trunk to make a bridge...";  // 英文叙述 (无未转义新行)

    void Start()
    {
        StartCoroutine(TypeText());
    }

    IEnumerator TypeText()
    {
        if (textUI != null)
        {
            textUI.text = "";  // 清空文本
            foreach (char c in fullText)
            {
                textUI.text += c;
                yield return new WaitForSeconds(0.05f);  // 打字速度
            }
        }
    }
}
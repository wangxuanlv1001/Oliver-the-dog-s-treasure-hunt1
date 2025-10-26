using UnityEngine;
using TMPro;
using System.Collections;

public class Typewriter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textUI;  // Inspector 拖 NarrativeText
    [SerializeField] private string fullText = "Oliver hesitated as he stood in front of the mysterious cave...";  // 自定义叙述

    void Start()
    {
        StartCoroutine(TypeText());
    }

    IEnumerator TypeText()
    {
        textUI.text = "";  // 清空文本
        foreach (char c in fullText)
        {
            textUI.text += c;
            yield return new WaitForSeconds(0.05f);  // 打字速度 (0.03f 快, 0.1f 慢)
        }
    }
}
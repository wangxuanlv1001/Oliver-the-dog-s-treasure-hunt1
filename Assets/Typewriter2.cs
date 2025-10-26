using UnityEngine;
using TMPro;
using System.Collections;

public class Typewriter2 : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textUI;  // 拖 NarrativeText2
    [SerializeField] private string fullText = "Oliver saw that the stream was blocking the way and used a tree trunk to make a bridge...";  // 原英文，下面修改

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
                yield return new WaitForSeconds(0.05f);  // 打字速度 (0.03f 快, 0.1f 慢)
            }
        }
    }
}
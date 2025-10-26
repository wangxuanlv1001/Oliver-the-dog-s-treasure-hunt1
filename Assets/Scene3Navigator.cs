using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Scene3Navigator : MonoBehaviour
{
    [SerializeField] private Button EndButton;  // Inspector 拖 "Next Scene" Button

    void Start()
    {
        // 绑定按钮点击事件
        if (EndButton != null)
        {
            EndButton.onClick.AddListener(GoToNextScene);
        }
    }

    public void GoToNextScene()
    {
        Debug.Log("跳转到下一页！");  // 可选日志

        SceneManager.LoadScene("Scene4");  // 改成你的下一个场景名 (e.g., "Scene3")
    }
}
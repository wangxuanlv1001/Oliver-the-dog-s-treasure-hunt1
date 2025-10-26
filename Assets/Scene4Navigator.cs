using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Scene4Navigator : MonoBehaviour
{
    [SerializeField] private Button endButton;  // Inspector 拖 "End button" Button

    void Start()
    {
        // 绑定按钮点击事件
        if (endButton != null)
        {
            endButton.onClick.AddListener(EndStory);
        }
    }

    public void EndStory()
    {
        Debug.Log("故事结束！");  // 可选日志

        SceneManager.LoadScene("End Scene");  // 跳转 End Scene
    }
}
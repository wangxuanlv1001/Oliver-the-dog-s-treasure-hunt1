using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EndNavigator : MonoBehaviour  // 类名匹配文件名
{
    [SerializeField] private Button backButton;  // Inspector 拖 "Back to Home" Button

    void Start()
    {
        // 绑定按钮点击事件
        if (backButton != null)
        {
            backButton.onClick.AddListener(BackToHome);
        }
    }

    public void BackToHome()
    {
        Debug.Log("返回首页！");  // 可选日志

        SceneManager.LoadScene("Home");  // 跳转 Home
    }
}
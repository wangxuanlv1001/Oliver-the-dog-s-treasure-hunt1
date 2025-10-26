using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Scene2Navigator : MonoBehaviour
{
    [SerializeField] private Button pushButton;  // Inspector 拖 "Next Scene" Button

    void Start()
    {
        // 绑定按钮点击事件
        if (pushButton != null)
        {
            pushButton.onClick.AddListener(PushTrunk);
        }
    }

    public void PushTrunk()
    {
        Debug.Log("推树干过河！");

        SceneManager.LoadScene("Scene3");  // 跳转 Scene3
    }
}
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HomeNavigator : MonoBehaviour
{
    [SerializeField] private Button startButton;  // Inspector 拖 StartButton
    [SerializeField] private AudioSource bgmAudio;  // 拖 BGM Audio Source
    [SerializeField] private AudioSource clickSound;  // 拖点击 Audio Source

    void Start()
    {
        if (startButton != null)
        {
            startButton.onClick.AddListener(StartAdventure);
        }

        if (bgmAudio != null)
        {
            bgmAudio.Play();  // 启动 BGM
        }
    }

    public void StartAdventure()
    {
        if (clickSound != null)
        {
            clickSound.PlayOneShot(clickSound.clip);  // 点击声
        }

        Debug.Log("Oliver 的冒险开始！");

        SceneManager.LoadScene("Scene1");  // 跳转 Scene1
    }
}
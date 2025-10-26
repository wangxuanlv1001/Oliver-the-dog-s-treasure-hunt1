using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Scene1Navigator : MonoBehaviour
{
    [SerializeField] private Button enterButton;  // Inspector 拖 "Enter Cave" Button
    [SerializeField] private AudioSource caveBGM;  // 拖洞口 BGM Audio Source
    [SerializeField] private AudioSource walkSound;  // 拖脚步 Audio Source

    void Start()
    {
        if (enterButton != null)
        {
            enterButton.onClick.AddListener(EnterCave);
        }

        if (caveBGM != null)
        {
            caveBGM.Play();  // 启动洞口 BGM
        }
    }

    public void EnterCave()
    {
        if (walkSound != null)
        {
            walkSound.PlayOneShot(walkSound.clip);  // 脚步声
        }

        Debug.Log("进入神秘洞穴！");

        // 触发 Oliver 走入动画 (如果有 Animator)
        Animator oliverAnim = GameObject.Find("Oliver").GetComponent<Animator>();
        if (oliverAnim != null)
        {
            oliverAnim.Play("WalkIn");
        }

        SceneManager.LoadScene("Scene2");  // 跳转 Scene2
    }
}
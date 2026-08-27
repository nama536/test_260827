using UnityEngine;

public class TitleManager : MonoBehaviour
{
    void Start()
    {
        SoundManager.Instance.BGM(0, 0.5f);
    }

    public void StartButton(string sceneName)
    {
        StartCoroutine(FadeAndSceneChange.Instance.SceneChange(sceneName));
    }
}

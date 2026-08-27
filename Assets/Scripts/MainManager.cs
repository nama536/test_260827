using UnityEngine;

public class MainManager : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(FadeAndSceneChange.Instance.FadeIn());
        SoundManager.Instance.BGM(1, 0.7f);
    }
}

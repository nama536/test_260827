using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeAndSceneChange : MonoBehaviour
{
    public static FadeAndSceneChange Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else { Destroy(gameObject); }
    }

    private float _fadeTime = 2f;
    [SerializeField] Image _fadeImage;

    public IEnumerator SceneChange(string sceneName)
    {
        _fadeImage.gameObject.SetActive(true);
        float t = 0f;
        while(t <= _fadeTime)
        {
            t += Time.deltaTime;
            _fadeImage.color = new Color(0f, 0f, 0f, t / _fadeTime);

            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }

    public IEnumerator FadeIn()
    {
        float t = _fadeTime;
        while(t >= 0)
        {
            t -= Time.deltaTime;
            _fadeImage.color = new Color(0f, 0f, 0f, t / _fadeTime);

            yield return null;
        }
        _fadeImage.gameObject.SetActive(false);
    }
}

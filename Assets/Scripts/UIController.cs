using System.Collections;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] GameObject _gachaUI;
    [SerializeField] GameObject _settingUI;
    [SerializeField] Material _flashMaterial;

    #region Get UUID
    [Header("UUIDの設定")]
    [SerializeField] private Button _uuidButton;
    #endregion

    #region Set Register
    [Header("名前の登録")]
    [SerializeField] private Button _registerButton;
    [SerializeField] private TMP_InputField _inputField;
    #endregion

    #region Session ID
    [Header("Session ID の取得")]
    [SerializeField] private Button _sessionIdButton;
    #endregion

    [Header("ガチャを引く")]
    public TextMeshProUGUI SelectGachaListIDText;

    [Header("カードイメージ表示")]
    [SerializeField] private Image _cardImage;

    private GachaMethod _gachaMethod;

    private void Start()
    {
        _gachaMethod = new GachaMethod();
        //　UUIDボタンを押したらGetUUIDが非同期で呼び出されるのを登録
        _uuidButton.onClick.AddListener(() => GetUUID().Forget());
        //　Registerボタンを押したら設定した名前を登録する
        _registerButton.onClick.AddListener(() => SetRegister().Forget());
        //　SessionIDボタンを押したらSessionIDを取得する
        _sessionIdButton.onClick.AddListener(() => GetSessionID().Forget());
        
        _flashMaterial.SetFloat("_FlashAmount", 0f);
    }

    /// <summary>
    /// UUIDの取得
    /// </summary>
    /// <returns></returns>
    private async UniTask GetUUID()
    {
        await _gachaMethod.GetUUID();
        _uuidButton.interactable = false;
    }

    /// <summary>
    /// 名前の登録
    /// </summary>
    /// <returns></returns>
    private async UniTask SetRegister()
    {
        //　選択したテキストがnullまたはスペースだけだった場合はtrue
        if (string.IsNullOrWhiteSpace(_inputField.text)) return;
        //　入力した名前を登録する
        await _gachaMethod.RegisterUUID(_inputField.text);
        _registerButton.interactable = false;
    }

    /// <summary>
    /// SessionIDの取得
    /// </summary>
    /// <returns></returns>
    private async UniTask GetSessionID()
    {
        await _gachaMethod.GetSessionID();
        _sessionIdButton.interactable = false;

        _settingUI.SetActive(false);
        _gachaUI.SetActive(true);
    }

    public async UniTask GetGachaCard()
    {
        //　選択したガチャのIDがemptyだったら処理を抜ける
        if (SelectGachaListIDText.text.Equals("empty")) return;
        //　選択したガチャのIDを使ってガチャを引く
        await _gachaMethod.GetGachaID(SelectGachaListIDText.text);
        //　ガチャのIDが空だったら処理を抜ける
        if (_gachaMethod.GachaIDs.Count == 0) return;

        GetCardImage(_gachaMethod.GachaIDs[0].ToString()).Forget();
    }

    private async UniTask GetCardImage(string cardId)
    {
        await _gachaMethod.GetCardImage(cardId,
            (sprite) =>
            {
                _cardImage.sprite = sprite;
                _cardImage.SetNativeSize();
            });

        StartCoroutine(Flash());
    }

    int i;
    private IEnumerator Flash()
    {
        ++i;
        _flashMaterial.SetFloat("_FlashAmount", 10f);

        yield return new WaitForSeconds(3f);
        --i;
        if (i == 0) _flashMaterial.SetFloat("_FlashAmount", 0f);
    }
}

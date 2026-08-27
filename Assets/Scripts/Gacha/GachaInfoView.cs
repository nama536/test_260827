using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class GachaInfoView : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private TextMeshProUGUI _idNumberText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;

    private System.Action<string> _selectIDAction;

    /// <summary>
    /// ガチャの情報を表示する
    /// </summary>
    /// <param name="idNumber">ガチャID</param>
    /// <param name="name">ガチャシリーズ名</param>
    /// <param name="description">ガチャシリーズの内容</param>
    /// <param name="selectIDAction">選択したIDを返す関数の登録</param>
    public void SetInfo(string idNumber,
                        string name, 
                        string description, 
                        System.Action<string> selectIDAction)
    {
        _idNumberText.text = idNumber.ToString();
        _nameText.text = name;
        _descriptionText.text = description;
        _selectIDAction = selectIDAction;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _selectIDAction?.Invoke(_idNumberText.text);
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardIdPanelView : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private TextMeshProUGUI _cardIdText;
    private System.Action<string> _selectIDAction;

    /// <summary>
    /// カードIDを確定し選択時のアクションを登録する
    /// </summary>
    /// <param name="cardId">カードID</param>
    /// <param name="selectionIDAction">選択時のアクション</param>
    public void SetCardId(string cardId, System.Action<string> selectIDAction)
    {
        _cardIdText.text = cardId;
        _selectIDAction = selectIDAction;
    }

    /// <summary>
    /// カードIDが選択されたときに呼び出される
    /// </summary>
    /// <param name="eventData">ポインターイベントデータ</param>
    public void OnPointerDown(PointerEventData eventData)
    {
        _selectIDAction?.Invoke(_cardIdText.text);
    }
}

using TMPro;
using UnityEngine;

public class CardInfoView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _cardIdText;
    [SerializeField] private TextMeshProUGUI _cardNameText;
    [SerializeField] private TextMeshProUGUI _offenseText;
    [SerializeField] private TextMeshProUGUI _defenseText;
    [SerializeField] private TextMeshProUGUI _cardDescriptionText;

    public void SetCardInfo(CardInfoMethod.CardInfo cardInfo)
    {
        _cardIdText.text = cardInfo.card_id;
        _cardNameText.text = cardInfo.card_name;
        _offenseText.text = cardInfo.offense.ToString();
        _defenseText.text = cardInfo.defense.ToString();
        _cardDescriptionText.text = cardInfo.description;
    }
}

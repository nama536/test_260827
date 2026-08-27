using System.Collections;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

public class ButtonController : MonoBehaviour
{
    [SerializeField] UIDocument _uIDocument;
    public Button NormalGachaB, SpecialGachaB;
    [SerializeField] UIController _uIController;

    private void OnEnable()
    {
        VisualElement root = _uIDocument.rootVisualElement;

        NormalGachaB = root.Q<Button>("NormalGacha");
        SpecialGachaB = root.Q<Button>("SpecialGacha");

        NormalGachaB.clicked += NormalGacha;
        SpecialGachaB.clicked += SpecialGacha;
    }

    private void NormalGacha()
    {
        SoundManager.Instance.SE(0, 1f);

        _uIController.SelectGachaListIDText.text = "1";
        _uIController.GetGachaCard().Forget();
    }

    private void SpecialGacha()
    {
        SoundManager.Instance.SE(1, 1f);

        _uIController.SelectGachaListIDText.text = "100";
        _uIController.GetGachaCard().Forget();
    }

    private void OnDisable()
    {
        NormalGachaB.clicked -= NormalGacha;
        SpecialGachaB.clicked -= SpecialGacha;
    }
}

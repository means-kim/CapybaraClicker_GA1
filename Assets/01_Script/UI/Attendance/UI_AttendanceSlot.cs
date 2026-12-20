using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창의 칸 하나에 일차·아이콘·양과 상태를 표시하는 UI
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _check;
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private TextMeshProUGUI _amountText;

    public void Refresh(int day, Currency reward, Sprite icon)
    {
        // 일차를 "N일차"로 적는다
        _dayText.text = $"{day}일차";

        // 재화 종류에 맞는 그림을 넣는다
        _coinImage.sprite = icon;

        // 양을 K·M 단위로 줄여 적는다
        _amountText.text = reward.ToFormattedString();

        // 칸 상태는 아직 모두 "아직 오지 않은 칸"이라 받은 칸·오늘 칸 표시를 끈다
        _highlight.SetActive(false);
        _check.SetActive(false);
    }
}

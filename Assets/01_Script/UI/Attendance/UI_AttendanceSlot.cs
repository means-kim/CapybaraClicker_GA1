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

    public void Refresh(int day, Currency reward, Sprite icon, AttendanceSlotState state)
    {
        // 일차를 "N일차"로 적는다
        _dayText.text = $"{day}일차";

        // 재화 종류에 맞는 그림을 넣는다
        _coinImage.sprite = icon;

        // 양을 K·M 단위로 줄여 적는다
        _amountText.text = reward.ToFormattedString();

        // 받은 칸은 Check, 오늘 받을 칸은 Highlight를 켜고 나머지는 끈다
        _check.SetActive(state == AttendanceSlotState.Claimed);
        _highlight.SetActive(state == AttendanceSlotState.Ready);
    }
}

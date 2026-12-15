using UnityEngine;

// 클릭을하면 카피바라 맞고 싶다.
public class Capybara : MonoBehaviour
{
    private FeedBackContainer _feedBackContainer;

    private void Awake()
    {
        _feedBackContainer = GetComponentInChildren<FeedBackContainer>();
    }

    public void Hit(double damage, Vector2 hitPosition, ClickType clickType)
    {
        Debug.Log($"카피바라를 때렸다! 데미지 {damage}");

        // 타격 정보를 만든다
        ClickInfo clickInfo = new ClickInfo(damage, hitPosition, clickType);

        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, damage));

        // 타격 정보를 피드백에 전달해 재생한다
        _feedBackContainer.PlayAll(clickInfo);
    }
}

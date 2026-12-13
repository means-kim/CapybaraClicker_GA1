using UnityEngine;

// 클릭을하면 카피바라 맞고 싶다.
public class Capybara : MonoBehaviour
{
    private FeedBackContainer _feedBackContainer;

    private void Awake()
    {
        _feedBackContainer = GetComponentInChildren<FeedBackContainer>();
    }

    public void Hit(double damage)
    {
        Debug.Log($"카피바라를 때렸다! 데미지 {damage}");

        GameManager.Instance.AddGold(damage);

        _feedBackContainer.PlayAll();
    }
}

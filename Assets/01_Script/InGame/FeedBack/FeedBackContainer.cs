using UnityEngine;

// 자식의 IFeedBack을 모아 두고 한꺼번에 재생하는 클래스
public class FeedBackContainer : MonoBehaviour
{
    private IFeedBack[] _feedBacks;

    private void Awake()
    {
        // 자신과 자식에 붙은 피드백을 모은다
        _feedBacks = GetComponentsInChildren<IFeedBack>();
    }

    public void PlayAll(ClickInfo clickInfo)
    {
        // 모은 피드백에 타격 정보를 넘겨 차례로 재생한다
        foreach (IFeedBack feedBack in _feedBacks)
        {
            feedBack.Play(clickInfo);
        }
    }
}

using DG.Tweening;
using UnityEngine;

// 클릭을하면 카피바라 맞고 싶다.
public class Capybara : MonoBehaviour
{
    private ScaleFeedBack _scaleFeedBack;
    private FlashFeedBack _flashFeedBack;

    private void Awake()
    {
        _scaleFeedBack = GetComponentInChildren<ScaleFeedBack>();
        _flashFeedBack = GetComponentInChildren<FlashFeedBack>();
    }
    
    public void Hit(double damage)
    {
        Debug.Log($"카피바라를 때렸다! 데미지 {damage}");
        
        GameManager.Instance.AddGold(damage);
        
        _scaleFeedBack.PlayScale();
        
        _flashFeedBack.PlayFlash();
    }
}

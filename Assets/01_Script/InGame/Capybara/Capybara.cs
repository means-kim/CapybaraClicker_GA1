using DG.Tweening;
using UnityEngine;

// 클릭을하면 카피바라 맞고 싶다.
public class Capybara : MonoBehaviour
{
    private IFeedBack[] _feedBacks;

    private void Awake()
    {
        _feedBacks = GetComponentsInChildren<IFeedBack>();
    }
    
    public void Hit(double damage)
    {
        Debug.Log($"카피바라를 때렸다! 데미지 {damage}");
        
        GameManager.Instance.AddGold(damage);

        foreach (IFeedBack feedBack in _feedBacks)
        {
            feedBack.Play();
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

// 클릭을 하면 카피바라를 때리는 클리커
public class Clicker : MonoBehaviour
{
    private void Update()
    {
        // 클릭을 처리한다
        HandleClick();
    }

    // 이번 프레임에 누른 위치에 카피바라가 있으면 때린다
    private void HandleClick()
    {
        // 포인터가 없거나 이번 프레임에 누르지 않았으면 끝낸다
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame)
        {
            return;
        }
        
        // 스크린 좌표게를 월드 좌표게로 변경
        Vector2 screenPosition = pointer.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        
        // 콜라이더 감지
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }
        
        // 카피바라 확인 및 때리기
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            capybara.Hit(UpgradeManager.Instance.ClickPower, worldPosition, ClickType.Manual);
        }
    }
}

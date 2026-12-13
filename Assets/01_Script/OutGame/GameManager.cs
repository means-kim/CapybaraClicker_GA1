using UnityEngine;

// 클릭 파워와 자동 파워 같은 게임 전역 값을 관리하는 클래스
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;
}

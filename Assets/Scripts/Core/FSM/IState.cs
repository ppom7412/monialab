namespace Monialab.Core
{
    /// <summary>StateMachine의 상태 하나. 상태 객체는 소유자(예: 직원)마다 따로 만든다.</summary>
    public interface IState
    {
        void Enter();
        void Tick(float deltaTime);
        void Exit();
    }
}

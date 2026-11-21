namespace Monialab.Core
{
    /// <summary>
    /// 유저 조작 하나를 캡슐화한다(가구 배치, 작업 지침 변경, 직원 방 배정 등).
    /// Redo는 Execute를 다시 호출하므로, Execute는 현재 상태에서 다시 실행해도 맞게 동작해야 한다.
    /// </summary>
    public interface ICommand
    {
        /// <summary>로그와 UI에 표시할 설명.</summary>
        string Description { get; }

        /// <summary>실행한다. 실행할 수 없으면 false를 반환하고 상태를 바꾸지 않는다(기록되지 않음).</summary>
        bool Execute();

        /// <summary>Execute로 바뀐 상태를 되돌린다.</summary>
        void Undo();
    }
}

namespace Game.Runtime.Core
{
    /// <summary>UpdateManager가 버킷을 도는 순서. 값이 작을수록 먼저 실행된다.</summary>
    public enum UpdateOrder
    {
        Early = 0,
        Player = 1,
        Default = 2,
        Late = 3,
    }

    /// <summary>MonoBehaviour.Update 대신 UpdateManager에 등록해 프레임 로직을 받는다.</summary>
    public interface IUpdatable
    {
        UpdateOrder UpdateOrder { get; }
        void OnUpdate(float deltaTime);
    }

    /// <summary>MonoBehaviour.FixedUpdate 대신 UpdateManager에 등록해 물리 틱을 받는다.</summary>
    public interface IFixedUpdatable
    {
        void OnFixedUpdate(float fixedDeltaTime);
    }
}

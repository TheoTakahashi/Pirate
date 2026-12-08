namespace Game.Runtime.Core
{
    public enum UpdateOrder
    {
        Early = 0,
        Player = 1,
        Default = 2,
        Late = 3,
    }

    public interface IUpdatable
    {
        UpdateOrder UpdateOrder { get; }
        void OnUpdate(float deltaTime);
    }

    public interface IFixedUpdatable
    {
        void OnFixedUpdate(float fixedDeltaTime);
    }
}

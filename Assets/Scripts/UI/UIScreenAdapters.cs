namespace Game.UI
{
    public sealed class SettingsMenuScreen : IUIScreen
    {
        readonly SettingsMenuPresenter _presenter;

        public SettingsMenuScreen(SettingsMenuPresenter presenter) => _presenter = presenter;

        public void Enter() => _presenter.Enter();
        public void Exit() => _presenter.Exit();
    }
}

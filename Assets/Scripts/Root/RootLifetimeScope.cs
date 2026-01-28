using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Root
{
    public class RootLifetimeScope : LifetimeScope
    {
        private GameInput _gameInput;
        
        protected override void Configure(IContainerBuilder builder)
        {
            _gameInput = new GameInput();
            _gameInput.Enable();
            builder.RegisterInstance(_gameInput);
        }
    }
}
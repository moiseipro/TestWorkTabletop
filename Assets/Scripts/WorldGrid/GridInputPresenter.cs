using System.Runtime.CompilerServices;
using VContainer;
using VContainer.Unity;

namespace WorldGrid
{
    public class GridInputPresenter: ITickable
    {
        [Inject] private readonly GridInputProvider _gridInputProvider;
        
        public void Tick()
        {
            _gridInputProvider.UpdateInput();
        }
    }
}
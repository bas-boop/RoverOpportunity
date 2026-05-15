using UnityEngine;

using Framework.Event;

namespace Gameplay.GameState
{
    public sealed class GameInitializer : MonoBehaviour
    {
        private void Start() => EventObserver.InvokeEvent(ObserverEventType.GAME_BEGIN);
    }
}
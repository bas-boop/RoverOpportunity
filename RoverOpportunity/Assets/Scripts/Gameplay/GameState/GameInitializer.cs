using UnityEngine;

using Framework;

namespace Gameplay.GameState
{
    public sealed class GameInitializer : MonoBehaviour
    {
        private void Start()
        {
            Debug.Log(Points.Instance.GetProfit());
        }
    }
}
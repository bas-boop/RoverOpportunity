using UnityEngine;

namespace Framework.Score
{
    public sealed class PointsConnector : MonoBehaviour
    {
        public void IncreasePoints() => Points.Instance.IncreasePoints();

        public void ResetPointsAndProfit() => Points.Instance.ResetPointsAndProfit();

        public int GetPoints() => Points.Instance.GetPoints();

        public void AddProfit(int amount) => Points.Instance.AddProfit(amount);

        public bool SubtractProfit(int amount) => Points.Instance.SubtractProfit(amount);

        public int GetProfit() => Points.Instance.GetProfit();

        public void IncreaseLevelProgress() => Points.Instance.IncreaseLevelProgress();

        public int GetLevelProgress() => Points.Instance.GetLevelProgress();
    }
}
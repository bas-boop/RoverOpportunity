using FrameWork.Attributes;

namespace Framework
{
    public enum CardinalDirections
    {
        [Vector2Value(1, 0)] NORTH,
        [Vector2Value(1, 1)] NORTH_EAST,
        [Vector2Value(1, -1)] NORTH_WEST,
        [Vector2Value(0, 1)] EAST,
        [Vector2Value(-1, 0)] SOUTH,
        [Vector2Value(-1, 1)] SOUTH_EAST,
        [Vector2Value(-1, -1)] SOUTH_WEST,
        [Vector2Value(0, -1)] WEST
    }
}
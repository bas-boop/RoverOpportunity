using Framework.Attributes;

namespace Framework.Audio
{
    public enum GlobalParams
    {
        [StringValue("Acceleration")] ACCELERATION,
        [StringValue("Battery")] BATTERY,
        [StringValue("Bonk Damage")] BONK_DAMAGE,
        [StringValue("Gamestate")] GAMESTATE,
        [StringValue("Rover Health")] ROVER_HEALTH,
        [StringValue("Sandstorm Timer")] SANDSTORM_TIMER,
        [StringValue("Speed")] SPEED,
        [StringValue("Steering")] STEERING,
        [StringValue("Timer")] TIMER,
        [StringValue("Dead")] DEATH,
        [StringValue("Rock Quota")] ROCK_QUOTA
    }
}
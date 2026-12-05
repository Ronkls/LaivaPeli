using Godot;

namespace GA.Ships
{
    [GlobalClass]
    public partial class IsPlayerDeadCondition : AIConditionBase
    {
        public override bool Decide(EnemyShip ship)
        {
            if (Level.Current?.Player == null)
                return false;

            HealthComponent health = Level.Current.Player.Health;

            if (health == null)
                return false;

            return health.CurrentHealth <= 0f;
        }
    }
}
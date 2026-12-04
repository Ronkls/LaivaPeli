using Godot;
using System;

namespace GA.Ships
{
    [GlobalClass]
    public partial class StopMovementAction : AIActionBase
    {
        public override void Act(EnemyShip ship, float deltaTime = 0)
        {
            if (ship == null)
                return;

            Vector3 velocity = ship.Velocity;
            velocity.X = 0;
            velocity.Z = 0;

            ship.Velocity = velocity;
            ship.MoveAndSlide();
        }
    }
}
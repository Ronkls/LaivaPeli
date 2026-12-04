using Godot;
using System;

namespace GA.Ships
{
    [GlobalClass]
    public partial class FireCannonAction : AIActionBase
    {
        [Export] private float _fireCooldown = 2f;
        [Export] private float _fireForce = 20f;
        [Export] private float _aimTolerance = 5f;

        public override void Act(EnemyShip ship, float deltaTime = 0)
        {
            if (ship == null || ship.Target == null || ship.SelectedCannon == null)
            {
                return;
            }

            Vector3 direction = (ship.Target.TargetPosition - ship.SelectedCannon.GlobalPosition).Normalized();
            Vector3 cannonDirection = ship.SelectedCannon.GlobalBasis.Z.Normalized();

            direction.Y = 0f;
            cannonDirection.Y = 0f;

            float angle = cannonDirection.AngleTo(direction);

            if (angle > Mathf.DegToRad(_aimTolerance))
                return;

            ship.CannonFireCooldown -= deltaTime;

            if (ship.CannonFireCooldown > 0)
                return;

            CannonBallPool pool = Level.Current?.CannonBallPool;

            if (pool == null)
                return;

            CannonBall cannonBall = pool.GetCannonBall();
            cannonBall.GlobalPosition = ship.SelectedCannon.GlobalPosition;

            cannonBall.Fire(direction, _fireForce);

            ship.CannonFireCooldown = _fireCooldown;
        }
    }
}
using GA.Ships;
using Godot;
using System;

namespace GA.Ships
{
    [GlobalClass]
    public partial class AimCannonsAction : AIActionBase
    {
        public override void Act(EnemyShip ship, float deltaTime = 0)
        {
            if (ship == null || ship.ShipData == null || ship.RightCannon == null || ship.LeftCannon == null || ship.Target == null)
            {
                return;
            }

            Vector3 targetPosition = ship.Target.TargetPosition;

            Vector3 rightDirection = (targetPosition - ship.RightCannon.GlobalPosition).Normalized();
            Vector3 leftDirection = (targetPosition - ship.LeftCannon.GlobalPosition).Normalized();

            Vector3 rightCannonDirection = ship.RightCannon.GlobalBasis.Z.Normalized();
            Vector3 leftCannonDirection = ship.LeftCannon.GlobalBasis.Z.Normalized();

            float rightAngle = rightCannonDirection.AngleTo(rightDirection);
            float leftAngle = leftCannonDirection.AngleTo(leftDirection);

            Vector3 selectedCannonDirection = rightAngle <= leftAngle ? rightCannonDirection : leftCannonDirection;
            Vector3 selectedTargetDirection = rightAngle <= leftAngle ? rightDirection : leftDirection;

            float angle = Mathf.Atan2(selectedCannonDirection.Cross(selectedTargetDirection).Y, selectedCannonDirection.Dot(selectedTargetDirection));
            float maxTurn = Mathf.DegToRad(ship.ShipData.RotationSpeed * deltaTime);
            float turnAmount = Mathf.Clamp(angle, -maxTurn, maxTurn);

            ship.RotateY(turnAmount);
        }
    }
}
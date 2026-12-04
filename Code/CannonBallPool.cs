using Godot;
using System.Collections.Generic;

namespace GA.Ships
{
    public partial class CannonBallPool : Node
    {
        [Export] private PackedScene _cannonBallScene = null;
        [Export] private int _initalPoolSize = 10;

        private readonly Queue<CannonBall> _availableBalls = new();

        public override void _Ready()
        {
            for (int i = 0; i < _initalPoolSize; i++)
            {
                CannonBall cannonBall = CreateCannonBall();
                _availableBalls.Enqueue(cannonBall);
            }
        }

        private CannonBall CreateCannonBall()
        {
            CannonBall cannonBall = _cannonBallScene.Instantiate<CannonBall>();

            AddChild(cannonBall);
            cannonBall.Initialize(this);
            cannonBall.Deactivate();

            return cannonBall;
        }

        private CannonBall GetCannonBall()
        {
            CannonBall cannonBall = _availableBalls.Count > 0 ? _availableBalls.Dequeue() : CreateCannonBall();

            cannonBall.Activate();
            return cannonBall;
        }

        public void ReturnCanonBall(CannonBall cannonBall)
        {
            cannonBall.Deactivate();
            _availableBalls.Enqueue(cannonBall);
        }
    }
}
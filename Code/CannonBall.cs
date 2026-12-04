using Godot;
using System;

namespace GA.Ships
{
	public partial class CannonBall : RigidBody3D
	{
		private const float LifeTime = 5f;

		private CannonBallPool _pool = null;
		private float _lifeTimer = 0f;
		private bool _isActive = false;

		public override void _Ready()
		{
			BodyEntered += OnBodyEntered;
		}

		public override void _ExitTree()
		{
			BodyEntered -= OnBodyEntered;
		}

		public override void _PhysicsProcess(double delta)
		{
			if (!_isActive)
				return;

			_lifeTimer -= (float)delta;

			if (_lifeTimer <= 0f)
			{
				ReturnToPool();
			}
		}

		public void Initialize(CannonBallPool pool)
		{
			_pool = pool;
		}

		public void Fire(Vector3 direction, float force)
		{
			_lifeTimer = LifeTime;
			_isActive = true;

			Freeze = false;
			Sleeping = false;

			LinearVelocity = direction.Normalized() * force;
		}

		private void OnBodyEntered(Node body)
		{
			if (!_isActive)
				return;

			ReturnToPool();
		}

		private void ReturnToPool()
		{
			if (!_isActive)
				return;
			_isActive = false;
			_pool.ReturnCanonBall(this);
		}

		public void Deactivate()
		{
			_isActive = false;

			Freeze = true;
			Sleeping = false;

			LinearVelocity = Vector3.Zero;
			AngularVelocity = Vector3.Zero;
		}

		public void Activate()
		{
			Freeze = false;
			Sleeping = false;
		}
	}
}
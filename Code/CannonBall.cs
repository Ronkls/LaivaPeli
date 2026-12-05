using Godot;
using System;

namespace GA.Ships
{
	public partial class CannonBall : RigidBody3D
	{
		[Export] private float _damage = 25f;

		private const float LifeTime = 5f;

		private CannonBallPool _pool = null;
		private float _lifeTimer = 0f;
		private bool _isActive = false;

		private uint _collisionLayer;
		private uint _collisionMask;

		public override void _Ready()
		{
			_collisionLayer = CollisionLayer;
			_collisionMask = CollisionMask;

			ContactMonitor = true;
			MaxContactsReported = 1;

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
			GD.Print($"Connonball hit : {body.Name}");

			if (!_isActive)
				return;

			if (body is ShipBase ship && ship.Health != null)
			{
				ship.Health.TakeDamage(_damage);
			}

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

			Visible = false;

			CollisionLayer = 0;
			CollisionMask = 0;

			Freeze = true;
			Sleeping = true;

			LinearVelocity = Vector3.Zero;
			AngularVelocity = Vector3.Zero;
		}

		public void Activate()
		{
			Visible = true;

			CollisionLayer = _collisionLayer;
			CollisionMask = _collisionMask;

			Freeze = false;
			Sleeping = false;
		}
	}
}
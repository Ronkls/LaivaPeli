using Godot;

namespace GA.Ships
{
	public abstract partial class ShipBase : CharacterBody3D
	{
		[Export] private ShipData _shipData = null;
		[Export] private HealthComponent _healthComponent = null;
		[Export] private HealthBar _healthBar = null;

		public ShipData ShipData => _shipData;
		public HealthComponent Health => _healthComponent;

        public override void _Ready()
        {
            if(_healthBar != null && _healthComponent != null)
			{
				_healthBar.Initialize(_healthComponent);
			}
        }
	}
}
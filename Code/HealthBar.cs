using Godot;

namespace GA.Ships
{
	[GlobalClass]
	public partial class HealthBar : Node3D
	{
		[Export] private SubViewport _viewport = null;
		[Export] private ProgressBar _progressBar = null;
		[Export] private Sprite3D _sprite = null;

		private StyleBoxFlat _fillStyle = null;

		public override void _Ready()
		{
			_sprite.Texture = _viewport.GetTexture();

			_fillStyle = new StyleBoxFlat();
			_progressBar.AddThemeStyleboxOverride("fill", _fillStyle);
		}

		public void Initialize(HealthComponent health)
		{
			if (health == null)
				return;

			health.HealthChanged += UpdateHealthBar;

			UpdateHealthBar(health.CurrentHealth, health.MaxHealth);
		}

		private void UpdateHealthBar(float currentHealth, float maxHealth)
		{
			float percentage = maxHealth > 0f ? currentHealth / maxHealth : 0f;

			percentage = Mathf.Clamp(percentage, 0f, 1f);

			_progressBar.MaxValue = 100f;
			_progressBar.Value = percentage * 100f;

			Color healthColor = Colors.Red.Lerp(Colors.Green, percentage);

			_fillStyle.BgColor = healthColor;
		}
	}
}
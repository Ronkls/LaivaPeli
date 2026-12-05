using Godot;
using System;

namespace GA.Ships
{
    [GlobalClass]
    public partial class HealthComponent : Node
    {
        [Signal] public delegate void HealthChangedEventHandler(float currentHealth, float maxHealth);
        [Signal] public delegate void DiedEventHandler();

        [Export] private float _maxHealth = 100f;

        public float CurrentHealth { get; private set; }
        public float MaxHealth => _maxHealth;
        public float HealthPrecentage => _maxHealth > 0f ? CurrentHealth / _maxHealth : 0f;

        public override void _Ready()
        {
            CurrentHealth = _maxHealth;
            EmitSignal(SignalName.HealthChanged, CurrentHealth, MaxHealth);
        }

        public void TakeDamage(float amount)
        {
            if (CurrentHealth <= 0f || amount <= 0f)
                return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);

            EmitSignal(SignalName.HealthChanged, CurrentHealth, MaxHealth);

            if (CurrentHealth <= 0f)
            {
                EmitSignal(SignalName.Died);
            }
        }

        public void Heal(float amount)
        {
            if (CurrentHealth <= 0f || amount <= 0f)
                return;

            CurrentHealth = Mathf.Max(MaxHealth, CurrentHealth + amount);

            EmitSignal(SignalName.HealthChanged, CurrentHealth, MaxHealth);
        }
    }
}
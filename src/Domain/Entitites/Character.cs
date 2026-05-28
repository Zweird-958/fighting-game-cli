using FightingGameCLI.Domain.ValueObjects;

namespace FightingGameCLI.Domain.Entitites;

public class Character
{

  public string Name { get; }
  public int MaxHealth { get; }
  public int Health { get; private set; }
  public int AttackPoints { get; protected set; }
  public int HealCharges { get; set; } = CharacterConstants.DEFAULT_HEAL_CHARGES;
  public int HealAmount { get; } = CharacterConstants.DEFAULT_HEAL_AMOUNT;
  public bool IsAlive => Health > CharacterConstants.MINIMUM_HEALTH;
  public bool IsHealable => HealCharges > CharacterConstants.MINIMUM_HEAL_CHARGES;


  protected Character(string name, int health, int attackPoints)
  {
    Name = name;
    MaxHealth = health;
    Health = health;
    AttackPoints = attackPoints;

  }

  private void TakeDamage(int damage)
  {
    Health -= damage;
  }

  public void Heal()
  {
    Health += HealAmount;

    if (Health > MaxHealth)
    {
      Health = MaxHealth;
    }
  }

  public void Attack(Character target)
  {
    target.TakeDamage(AttackPoints);
  }
}
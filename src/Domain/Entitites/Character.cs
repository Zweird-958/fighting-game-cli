namespace FightingGameCLI.Domain.Entitites;

public class Character
{
  private readonly int MINIMUM_HEALTH = 0;

  public string Name { get; }
  public int MaxHealth { get; }
  public int Health { get; private set; }


  protected Character(string name, int health)
  {
    Name = name;
    MaxHealth = health;
    Health = health;
  }

  private void TakeDamage(int damage)
  {
    Health -= damage;
  }

  protected void Heal(int heal)
  {
    Health += heal;

    if (Health > MaxHealth)
    {
      Health = MaxHealth;
    }
  }

  protected static void Attack(Character target, int damage)
  {
    target.TakeDamage(damage);
  }

  protected bool IsAlive()
  {
    return Health > MINIMUM_HEALTH;
  }
}
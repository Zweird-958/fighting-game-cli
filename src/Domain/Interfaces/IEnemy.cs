namespace FightingGameCLI.Domain.Interfaces;

public interface IEnemy
{
  string Name { get; }
  int HealthPoints { get; }
  int AttackPoints { get; }
  int ArmorPoints { get; }
}
namespace FightingGameCLI.Application.Classes;

using FightingGameCLI.Domain.Interfaces;

public class Goblin : IEnemy
{
  public string Name => "Gobelin";
  public int HealthPoints => 60;
  public int AttackPoints => 10;
  public int ArmorPoints => 5;
}

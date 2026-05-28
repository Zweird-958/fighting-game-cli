using FightingGameCLI.Domain.Interfaces;

namespace FightingGameCLI.Domain.Entitites;

public class Enemy : Character
{
  public Enemy(IEnemy enemy) : base(enemy.Name, enemy.HealthPoints, enemy.AttackPoints) { }
}
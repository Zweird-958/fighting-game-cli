using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Application.Actions;
public class LogicalAi : IAiStrategy
{
  public ICombatAction ChooseAction(Enemy enemy, Hero hero)
  {
    if (enemy.Health <= hero.AttackPoints && enemy.IsHealable)
    {
      return new HealAction();
    }

    return new BasicAttackAction();
  }
}
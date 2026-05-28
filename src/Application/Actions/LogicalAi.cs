using FightingGameCLI.Application.Commands;
using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Application.Actions;

public class LogicalAi : IAiStrategy
{
  public ICommand ChooseAction(Enemy enemy, Hero hero)
  {
    if (enemy.Health <= hero.AttackPoints && enemy.IsHealable)
    {
      return new HealCommand(new HealAction());
    }

    return new BasicAttackCommand(new BasicAttackAction());
  }
}
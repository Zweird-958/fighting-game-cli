using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Application.Actions;

public class BasicAttackAction : ICombatAction
{
  public bool CanExecute(Hero hero) => true;

  public void Execute(Hero hero, Enemy target)
  {

    hero.Attack(target);
  }
}

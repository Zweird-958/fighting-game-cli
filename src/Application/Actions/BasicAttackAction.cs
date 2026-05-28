using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Application.Actions;

public class BasicAttackAction : ICombatAction
{
  public bool CanExecute(Character _) => true;

  public void Execute(Character attacker, Character target)
  {

    attacker.Attack(target);
  }
}

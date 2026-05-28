using FightingGameCLI.Domain.Entitites;
using FightingGameCLI.Domain.ValueObjects;

namespace FightingGameCLI.Application.Actions;

public class HealAction : ICombatAction
{
  public bool CanExecute(Character attacker) => attacker.HealCharges > CharacterConstants.MINIMUM_HEAL_CHARGES;

  public void Execute(Character attacker, Character _)
  {
    attacker.HealCharges -= 1;
    attacker.Heal();
  }
}

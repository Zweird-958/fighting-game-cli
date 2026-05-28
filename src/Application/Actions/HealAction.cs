using FightingGameCLI.Domain.Entitites;
using FightingGameCLI.Domain.ValueObjects;

namespace FightingGameCLI.Application.Actions;

public class HealAction : ICombatAction
{
  public bool CanExecute(Hero hero) => hero.HealCharges > CharacterConstants.MINIMUM_HEAL_CHARGES;

  public void Execute(Hero hero, Enemy target)
  {
    hero.HealCharges--;
    hero.Heal();
  }
}

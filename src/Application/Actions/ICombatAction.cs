using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Application.Actions;

public interface ICombatAction
{
  bool CanExecute(Character attacker);
  void Execute(Character attacker, Character target);
}
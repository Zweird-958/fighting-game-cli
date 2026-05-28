using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Application.Actions;

public interface ICombatAction
{
  bool CanExecute(Hero hero);
  void Execute(Hero hero, Enemy target);
}
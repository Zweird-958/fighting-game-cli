using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Application.Actions;

public interface ICombatHeroAction
{
  bool CanExecute(Hero hero);
  void Execute(Hero hero, Enemy target);
}
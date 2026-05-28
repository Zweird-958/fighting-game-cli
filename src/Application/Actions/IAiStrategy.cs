using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Application.Actions;

public interface IAiStrategy
{
  ICombatAction ChooseAction(Enemy enemy, Hero hero);
}
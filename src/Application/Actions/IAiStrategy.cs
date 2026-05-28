using FightingGameCLI.Application.Commands;
using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Application.Actions;

public interface IAiStrategy
{
  ICommand ChooseAction(Enemy enemy, Hero hero);
}
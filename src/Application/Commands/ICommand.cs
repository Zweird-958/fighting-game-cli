using FightingGameCLI.Application.States;

namespace FightingGameCLI.Application.Commands;

public interface ICommand
{
  bool CanExecute(CombatSession ctx);
  void Execute(CombatSession ctx);
}
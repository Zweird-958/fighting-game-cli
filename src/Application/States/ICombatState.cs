namespace FightingGameCLI.Application.States;

public interface ICombatState
{
  void Execute(CombatSession session);
}

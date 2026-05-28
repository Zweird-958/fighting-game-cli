namespace FightingGameCLI.Application.States;

public class VictoryState : ICombatState
{
  public void Execute(CombatSession session)
  {
    session.MarkAsFinished();
  }
}

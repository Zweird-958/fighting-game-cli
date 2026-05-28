namespace FightingGameCLI.Application.States;

public class DefeatState : ICombatState
{
  public void Execute(CombatSession session)
  {
    session.MarkAsFinished();
  }
}

namespace FightingGameCLI.Application.States;

public class DefeatState : ICombatState
{
  public void Execute(CombatSession session)
  {
    Console.WriteLine("Vous avez été vaincu...");
    session.MarkAsFinished();
  }
}

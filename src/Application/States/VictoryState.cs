namespace FightingGameCLI.Application.States;

public class VictoryState : ICombatState
{
  public void Execute(CombatSession session)
  {
    Console.WriteLine("Félicitations ! Vous avez vaincu tous les ennemis !");
    session.MarkAsFinished();
  }
}

namespace FightingGameCLI.Application.States;

public class BetweenWavesState : ICombatState
{

  public void Execute(CombatSession session)
  {
    session.ChangeWave();
    session.ChangeState(new PlayerTurnState());
  }
}

namespace FightingGameCLI.Application.States;

public class PlayerTurnState : ICombatState
{

  public void Execute(CombatSession session)
  {
    if (!session.Hero.IsAlive)
    {
      session.ChangeState(new DefeatState());
      return;
    }

    if (!session.HasLivingEnemies)
    {
      session.ChangeState(session.IsLastWave ? new VictoryState() : new BetweenWavesState());

      return;
    }

    session.ChangeState(new EnemyTurnState());
  }
}

namespace FightingGameCLI.Application.States;

public class EnemyTurnState : ICombatState
{
  public void Execute(CombatSession session)
  {
    if (!session.HasLivingEnemies)
    {
      session.ChangeState(session.IsLastWave ? new VictoryState() : new BetweenWavesState());
      return;
    }

    if (!session.Hero.IsAlive)
    {
      session.ChangeState(new DefeatState());
      return;
    }

    session.ChangeState(new PlayerTurnState());
  }
}

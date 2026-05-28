using FightingGameCLI.Infrastructure.Menus;

namespace FightingGameCLI.Application.States;

public class BetweenWavesState : ICombatState
{
  public void Execute(CombatSession session)
  {
    session.ChangeWave();
    session.SetEnemies();
    BetweenWavesMenu.Execute(session);
    session.ChangeState(new PlayerTurnState());
  }
}

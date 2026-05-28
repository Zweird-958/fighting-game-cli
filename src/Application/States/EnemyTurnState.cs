using FightingGameCLI.Application.Actions;
using FightingGameCLI.Application.Commands;
using FightingGameCLI.Domain.Entitites;
using FightingGameCLI.Infrastructure.Menus;

namespace FightingGameCLI.Application.States;

public class EnemyTurnState : ICombatState
{

  private LogicalAi _logicalAi = new();
  public void Execute(CombatSession session)
  {
    if (!session.HasLivingEnemies)
    {
      session.ChangeState(session.IsLastWave ? new VictoryState() : new BetweenWavesState());
      return;
    }

    foreach (Enemy enemy in session.Enemies.Where(e => e.IsAlive))
    {
      Console.WriteLine($"Au tour de {enemy.Name}...");
      ICommand command = _logicalAi.ChooseAction(enemy, session.Hero);
      command.Execute(session);
    }


    if (!session.Hero.IsAlive)
    {
      session.ChangeState(new DefeatState());
      return;
    }

    BetweenWavesMenu.Execute(session);
    session.ChangeState(new PlayerTurnState());
  }
}

using FightingGameCLI.Application.Actions;
using FightingGameCLI.Application.States;
using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Application.Commands;

public class BasicAttackCommand : ICommand
{
  private readonly ICombatAction _action;

  public BasicAttackCommand(ICombatAction action)
  {
    _action = action;
  }

  public bool CanExecute(CombatSession ctx)
      => _action.CanExecute(ctx.Hero);

  public void Execute(CombatSession ctx)
  {
    Enemy enemy = ctx.Enemies.First(e => e.IsAlive);

    if (ctx.CurrentState is PlayerTurnState)
    {
      _action.Execute(ctx.Hero, enemy);

      return;
    }

    _action.Execute(enemy, ctx.Hero);
  }
}
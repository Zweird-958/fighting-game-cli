using FightingGameCLI.Application.Actions;
using FightingGameCLI.Application.States;
using FightingGameCLI.Domain.Entitites;

namespace FightingGameCLI.Application.Commands;

public class SpecialSkillCommand : ICommand
{
  private readonly ICombatHeroAction _action;

  public SpecialSkillCommand(ICombatHeroAction action)
  {
    _action = action;
  }

  public bool CanExecute(CombatSession ctx)
      => _action.CanExecute(ctx.Hero);

  public void Execute(CombatSession ctx)
  {
    Enemy target = ctx.Enemies.First(e => e.IsAlive);
    _action.Execute(ctx.Hero, target);
  }
}
using FightingGameCLI.Application;
using FightingGameCLI.Application.Actions;
using FightingGameCLI.Application.States;
using FightingGameCLI.Domain.Enums;

public class ActionInvoker
{
  private readonly Dictionary<PlayerAction, Func<ICombatAction>> _actions = new()
  {
    [PlayerAction.BasicAttack] = () => new BasicAttackAction(),
    [PlayerAction.ClassSkill] = () => new SpecialSkillAction(),
    [PlayerAction.Heal] = () => new HealAction(),
  };

  public void Invoke(CombatSession ctx)
  {

    PlayerAction choice = PlayerTurnMenu.SelectAction();

    _actions[choice].Invoke().Execute(ctx.Hero, ctx.Enemies[0]);
  }
}
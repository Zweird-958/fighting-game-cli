using FightingGameCLI.Application.Actions;
using FightingGameCLI.Application.Commands;
using FightingGameCLI.Application.States;
using FightingGameCLI.Domain.Enums;

public class ActionInvoker
{
  private Dictionary<PlayerAction, Func<ICommand>> _commands = new()
  {
    [PlayerAction.BasicAttack] = () => new BasicAttackCommand(new BasicAttackAction()),
    [PlayerAction.ClassSkill] = () => new SpecialSkillCommand(new SpecialSkillAction()),
    [PlayerAction.Heal] = () => new HealCommand(new HealAction()),
  };

  public void Invoke(CombatSession ctx, PlayerAction action)
  {
    _commands[action].Invoke().Execute(ctx);
  }
}
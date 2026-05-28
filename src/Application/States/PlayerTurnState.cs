using FightingGameCLI.Application.Actions;
using FightingGameCLI.Application.Commands;
using FightingGameCLI.Domain.Enums;
using FightingGameCLI.Infrastructure.Menus;

namespace FightingGameCLI.Application.States;

public class PlayerTurnState : ICombatState
{

  private Dictionary<PlayerAction, ICommand> _commands = new()
  {
    [PlayerAction.BasicAttack] = new BasicAttackCommand(new BasicAttackAction()),
    [PlayerAction.ClassSkill] = new SpecialSkillCommand(new SpecialSkillAction()),
    [PlayerAction.Heal] = new HealCommand(new HealAction()),
  };

  public void Execute(CombatSession session)
  {
    PlayerAction action = PlayerTurnMenu.SelectAction();

    ICommand command = _commands[action];

    if (!command.CanExecute(session))
    {
      Console.WriteLine("Action non disponible. Veuillez en choisir une autre.");
      Execute(session);
      return;
    }

    command.Execute(session);

    session.Hero.CurrentSkillCooldown -= 1;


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

using FightingGameCLI.Domain.Enums;
using FightingGameCLI.Domain.ValueObjects;

namespace FightingGameCLI.Infrastructure.Menus;

public class PlayerTurnMenu
{
  private static Dictionary<PlayerAction, string> _actionDescriptions = new()
  {
    [PlayerAction.BasicAttack] = "Attaque de base",
    [PlayerAction.ClassSkill] = "Compétence de classe",
    [PlayerAction.Heal] = "Se soigner",
    [PlayerAction.ShowCombatLog] = "Afficher le journal du combat"
  };
  private static void ListActions()
  {
    Console.WriteLine("Choisissez une action :");
    foreach (PlayerAction action in MenuConstants.PLAYER_ACTIONS)
    {
      Console.WriteLine($"{(int)action}. {_actionDescriptions[action]}");
    }
  }

  public static PlayerAction SelectAction()
  {
    ListActions();
    string choix = Console.ReadLine() ?? "";
    if (!int.TryParse(choix, out int choixInt) || choixInt < MenuConstants.MINIMUM_CLASS_INDEX || choixInt > MenuConstants.PLAYER_ACTIONS.Length)
    {
      return SelectAction();
    }

    return MenuConstants.PLAYER_ACTIONS[choixInt - 1];
  }
}

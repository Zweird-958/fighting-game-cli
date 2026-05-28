using FightingGameCLI.Domain.Enums;
using FightingGameCLI.Domain.ValueObjects;

namespace FightingGameCLI.Application;

public class PlayerTurnMenu
{

  private static void ListActions()
  {
    Console.WriteLine("Choisissez une classe :");
    foreach (PlayerAction action in MenuConstants.PLAYER_ACTIONS)
    {
      Console.WriteLine($"{(int)action}. {action}");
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

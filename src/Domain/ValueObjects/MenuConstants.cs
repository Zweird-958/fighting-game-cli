using FightingGameCLI.Application.States;
using FightingGameCLI.Domain.Enums;

namespace FightingGameCLI.Domain.ValueObjects;

public static class MenuConstants
{
  public const int MINIMUM_CLASS_INDEX = 1;
  public static readonly HeroClass[] CLASSES = Enum.GetValues<HeroClass>();
  public static readonly PlayerAction[] PLAYER_ACTIONS = Enum.GetValues<PlayerAction>();
}
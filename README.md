# Fighting Game CLI — Tour par tour

Un jeu de rôle en console où le joueur incarne un héros qui affronte des vagues d'ennemis tour par tour. Ce projet applique les principes du **clean code** et implémente **4+ design patterns** pour une architecture modulaire et extensible.

## Installation

### Prérequis

- **.NET 10** ou supérieur
- Un terminal (bash, PowerShell, ou zsh)

### Setup

1. Clonez ou extrayez le projet :
```bash
cd /Users/julien/code/school/fighting-game-cli
```

2. Compilez la solution :
```bash
dotnet build
```

## Démarrage du jeu

```bash
dotnet run --project ./src/Cli
```

Suivez les invites pour :
1. Saisir le nom de votre héros
2. Choisir une classe (Warrior, Mage, Rogue)
3. Affronter 3 vagues d'ennemis

## Règles du jeu

### Classes disponibles

| Classe      | PV  | Attaque | Compétence                                           | Cooldown |
|-------------|-----|---------|------------------------------------------------------|----------|
| **Warrior** | 120 | 18      | Frappe lourde (dégâts × 1,5)                         | 2 tours  |
| **Mage**    | 80  | 12      | Éclair (logique à compléter)                         | 3 tours  |
| **Rogue**   | 90  | 12      | Coup critique (30% chance de doubler les dégâts)    | 2 tours  |

### Ennemi disponible

| Ennemi    | PV | Attaque | Armure | IA |
|-----------|----|---------|----|-----------|
| **Goblin** | 60 | 10 | 5 | Logique : heal si PV faible, sinon attaque |

### Déroulement du combat

Chaque tour du joueur :
1. Affichage de l'état (PV, cooldowns, ennemis vivants)
2. Menu d'actions :
   - **1 — Attaque de base** : inflige vos dégâts de base
   - **2 — Compétence** : utilise votre compétence de classe (si cooldown = 0)
   - **3 — Se soigner** : restaure 25 PV (max 2 utilisations)
   - **4 — Journal** : ⏳ menu item présent mais non implémenté
3. Après validation : chaque ennemi vivant utilise son IA

### Conditions de fin

- **Victoire** : Tous les ennemis de la vague 3 sont vaincus
- **Défaite** : Vos PV ≤ 0
- **Entre vagues** : +20 % PV max (arrondi supérieur) avant la vague suivante

## Architecture

### Structure en couches

Le projet suit une architecture en couches respectant la séparation des responsabilités (SRP) :

```
src/
├── Domain/                       # Métier : entités, interfaces (pas de dépendances)
│   ├── Entitites/
│   │   ├── Character.cs         # Classe de base (HP, dégâts, soin, IsAlive)
│   │   ├── Hero.cs              # Héros + cooldown compétence
│   │   └── Enemy.cs             # Ennemi
│   ├── Interfaces/
│   │   ├── IHero.cs             # Contrat classe de héros
│   │   └── IEnemy.cs            # Contrat classe d'ennemi
│   ├── Enums/
│   │   ├── HeroClass.cs
│   │   ├── EnemyType.cs
│   │   └── PlayerAction.cs
│   └── ValueObjects/
│       └── *Constants.cs        # CharacterConstants, CombatConstants, MenuConstants
│
├── Application/                  # Logique applicative
│   ├── States/                  # State pattern
│   │   ├── ICombatState.cs
│   │   ├── CombatSession.cs     # Contexte, gestion vagues
│   │   ├── PlayerTurnState.cs   # Tour joueur : menu + actions
│   │   ├── EnemyTurnState.cs    # Tour ennemis via IA
│   │   ├── BetweenWavesState.cs # Incrémente vague, charge ennemis
│   │   ├── VictoryState.cs
│   │   └── DefeatState.cs
│   │
│   ├── Actions/                 # Strategy + IA
│   │   ├── ICombatAction.cs     # Contrat (CanExecute, Execute)
│   │   ├── BasicAttackAction.cs
│   │   ├── HealAction.cs
│   │   ├── SpecialSkillAction.cs
│   │   ├── ActionInvoker.cs     # Mappe PlayerAction → ICommand
│   │   ├── IAiStrategy.cs       # Contrat IA
│   │   └── LogicalAi.cs         # Implémentation IA simple
│   │
│   ├── Commands/                # Command pattern
│   │   ├── ICommand.cs
│   │   ├── BasicAttackCommand.cs
│   │   ├── HealCommand.cs
│   │   └── SpecialSkillCommand.cs
│   │
│   └── Factories/               # Factory pattern
│       ├── HeroFactory.cs       # Crée Hero(Warrior|Mage|Rogue)
│       ├── EnemyFactory.cs      # Crée Enemy(Goblin)
│       ├── Heroes/
│       │   ├── Warrior.cs
│       │   ├── Mage.cs
│       │   └── Rogue.cs
│       └── Enemies/
│           └── Goblin.cs
│
├── Infrastructure/              # Couche console
│   └── Menus/
│       ├── CharacterCreationMenu.cs
│       ├── PlayerTurnMenu.cs
│       └── BetweenWavesMenu.cs
│
└── Cli/
    └── Program.cs               # Entry point, orchestration
```

### Dépendances

- **Domain** : aucune dépendance externe
- **Application** : dépend de Domain
- **Infrastructure** : couche console (UI)
- **Cli** : wiring et orchestration

## Design Patterns — Implémentation

| Pattern    | Classes / Interfaces | Rôle |
|------------|----------------------|------|
| **Factory**    | `HeroFactory` + Heroes (Warrior/Mage/Rogue), `EnemyFactory` + Goblin | Création centralisée extensible |
| **State**      | `ICombatState` + 5 états (PlayerTurn, EnemyTurn, BetweenWaves, Victory, Defeat) | Machine à états : séquençage tours |
| **Strategy**   | `IAiStrategy` + `LogicalAi` (IA ennemie) | Ennemis choisissent actions |
| **Command**    | `ICommand` + 3 commandes (Attack, Heal, Skill) | Encapsule actions joueur |
| **Observer**   | ⏳ À implémenter | Événements découplés (bonus) |

### Pourquoi ces patterns ?

- **Factory** : Centralise création; évite `new` dispersés; extensible (ajouter classe/ennemi sans toucher menu)
- **State** : Élimine cascades `if/else`; transitions explicites; testable
- **Strategy** : Actions polymorphes; IA réutilisable; facile ajouter compétence nouvelle
- **Command** : Menu ↔ logique découplage; préparation undo/replay

## SOLID — Principes appliqués

| Principe | Application |
|----------|-------------|
| **S** — SRP | UI console ≠ règles métier ≠ création entités |
| **O** — Open/Closed | Ajouter héros/action sans modifier menu/states/factories |
| **L** — Liskov | Tout `ICommand` / `ICombatAction` / `IAiStrategy` respecte contrat |
| **I** — Interface Segregation | Interfaces spécialisées : `ICommand`, `ICombatAction`, `IAiStrategy` |
| **D** — Dependency Inversion | `CombatSession` dépend `ICombatState` (abstrait), pas implémentations |

## Qualité du code

- ✅ **Méthodes courtes** : ≤ 20 lignes (sauf states)
- ✅ **Constantes nommées** : `CharacterConstants`, `MenuConstants` → pas de nombres magiques
- ✅ **Nommage cohérent** : français/anglais cohérent par domaine
- ✅ **Gestion entrées** : validation menu, rechute si choix invalide
- ✅ **Pas de god classes** : responsabilités séparées
- ⏳ **Tests** : à ajouter (xUnit/NUnit)

## État actuel & TODO

### ✅ Implémenté
- ✅ Factory pattern (HeroFactory, EnemyFactory)
- ✅ State pattern (5 états + transitions)
- ✅ Strategy pattern (Actions, IA)
- ✅ Command pattern (3 commandes)
- ✅ Menu création + sélection actions
- ✅ Dégâts, soins, cooldown compétence
- ✅ IA ennemie (LogicalAi simple)

### ⏳ À compléter

| Tâche | Priorité | Statut |
|-------|----------|--------|
| Mage skill : implémentation Éclair | 🔴 Haute | Placeholder |
| ShowCombatLog (action 4) | 🟡 Moyenne | Non implémenté |
| Multi-wave loading | 🟡 Moyenne | À brancher |
| Observer pattern (journal) | 🟢 Bonus | Non implémenté |
| Tests unitaires | 🟢 Bonus | Non implémenté |

## Fichiers clés à modifier

### 1. Compléter IA Mage
```csharp
// src/Application/Factories/Heroes/Mage.cs
public void UseSkill(Enemy target)
{
    // Éclair : 20 dégâts fixes + ignore 50% armure
    int damage = 20 + (target.ArmorPoints / 2);  // À compléter
    target.ReceiveDamage(damage);
    Console.WriteLine($"⚡ Éclair inflige {damage} dégâts magiques");
}
```

### 2. Implémenter ShowCombatLog
- Créer `CombatJournal` (Observer pattern)
- Brancher action 4 dans `PlayerTurnState`

### 3. Charger ennemis par vague
```csharp
// Dans BetweenWavesState
session.LoadWaveEnemies();  // Utilise method ajoutée dans CombatSession
```

## Exemple de partie

```
Entrez votre nom de personnage:
> Aria

Choisissez une classe :
1. Warrior
2. Mage
3. Rogue
> 2

══════════ VAGUE 1/3 — Tour du joueur ══════════
Héros : Aria (Mage) PV : 80/80
Cooldown compétence : 0 tour(s)
Soins restants : 2

  [1] Goblin PV : 60/60

Choisissez une classe :
1. BasicAttack
2. ClassSkill
3. Heal
4. ShowCombatLog
> 1

Sélectionnez une cible (numéro) :
> 1
Aria attaque Goblin pour 12 dégâts
```

## Bonus & Améliorations futures

- [ ] **Observer pattern** : événements découplés → journal + console
- [ ] **Persistence** : sauvegarde scores JSON via `IScoreRepository`
- [ ] **IA avancée** : `RandomAi`, `AggressiveAi`, `DefensiveAi`
- [ ] **Decorator pattern** : buffs/debuffs temporaires
- [ ] **Builder pattern** : construction d'ennemis/vagues
- [ ] **Tests xUnit/NUnit** : couverture actions + transitions

## Commandes utiles

```bash
# Build
dotnet build

# Run
dotnet run --project ./src/Cli

# Test (une fois implémenté)
dotnet test

# Clean
dotnet clean
```

## Contributeurs & Support

Voir `tp_jeu_combat_cli.md` pour les spécifications complètes du TP dans `/Downloads/Archive/`.

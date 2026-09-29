# GPR-UN-APU-04 — ScriptableObjects

Projet d'accompagnement de la séance **ScriptableObjects, les données hors du code**.

Un stand de tir : trois tourelles automatiques visent la souris et tirent droit devant
elles ; en face, six cibles-tours encaissent. Tout ce qui se règle — cadence, dégâts,
chargeur, rechargement, prix — vit dans des assets, pas dans le code.

- **Unity 6000.4.12f1**, URP, Input System.
- Décors : [Kenney — Tower Defense Kit](https://kenney.nl/assets/tower-defense-kit) (CC0).

## Démarrer

Ouvrir la scène `Assets/01 - Scenes/Game.unity` et entrer en Play mode.
La souris vise, les tourelles tirent toutes seules.

| | |
|---|---|
| Détruire une cible | rapporte 30 or |
| Recharger | coûte de l'or (5 à 12 selon le profil) |
| Le chrono atteint zéro | les tourelles se taisent |
| **Boutique** | achète le profil suivant et retourne au jeu |
| **Nouvelle partie** | remet or, chrono et cibles à l'état des assets |

## Ce que chaque asset démontre

Tout est dans `Assets/08 - Settings/ScriptableObjects/`.

### `Profiles/` — une classe, plusieurs assets

`TurretProfile` porte la cadence, les dégâts, la portée, le chargeur, la durée et le
coût de rechargement, et la couleur du tir. Les trois profils **Mk I, Mk II, Mk III**
sont le même code : passer de l'un à l'autre ne demande aucune ligne de plus.
`Turret` ne contient aucun réglage numérique — seulement une référence au profil.

### `Shared/` — des données que personne ne se passe de la main à la main

| Asset | Type | Qui écrit | Qui lit |
|---|---|---|---|
| `Or` | `IntVariable` | les cibles détruites (+30), les rechargements (−coût), la boutique (−prix) | le HUD, la boutique, les tourelles |
| `Temps restant` | `IntVariable` | `GameClock` | le HUD, les tourelles (pour cesser le feu) |
| `Cibles debout` | `TowerSet` | chaque cible, dans `OnEnable` / `OnDisable` | le HUD |
| `Cibles detruites` | `TowerIdSet` | une cible qui tombe | les cibles au chargement de la scène |
| `Profil equipe` | `TurretProfileVariable` | la boutique | la tourelle de droite |

Aucun de ces objets ne connaît les autres : ils partagent un asset, pas une référence.

### `Towers/` — une identité qui survit au changement de scène

Un objet de scène disparaît quand la scène se décharge ; un asset, non. Chaque cible
référence un `TowerId`, et c'est cet asset — jamais la cible elle-même — qui entre
dans la liste des cibles détruites.

**La démonstration :** abattre deux ou trois cibles, aller en **Boutique**, revenir.
Les cibles abattues le sont toujours. Rien n'a été écrit sur le disque.

## Le piège à montrer

`IntVariable` sépare `initialValue`, sérialisé dans l'asset, de la valeur de jeu, qui
ne l'est pas (`[NonSerialized]`). Sans cette séparation, une partie jouée dans
l'éditeur laisserait son solde d'or dans le fichier, et la partie suivante en
hériterait — alors que dans un build, l'asset est en lecture seule et tout serait
perdu. Un ScriptableObject n'est pas un système de sauvegarde.

`RunController.RestartRun()` est le seul endroit qui remet ces valeurs à zéro, et il
le fait explicitement.

## Organisation

```
Assets/
├── 00 - Imports_Packs/   le kit Kenney (FBX + textures)
├── 01 - Scenes/          Game, Shop
├── 02 - Prefabs/         Turret, Target Tower
├── 03 - Scripts/
│   ├── Data/             les ScriptableObjects
│   ├── Gameplay/         Turret, Tower, GameClock, RunController
│   └── UI/               GameHud, ShopScreen
├── 06 - Rendering/       matériaux, UXML / USS
└── 08 - Settings/        URP, Input, et les assets de données
```

Le HUD relit les assets à chaque image. Se faire **prévenir** au lieu de relire est le
sujet de la séance suivante, `GPR-UN-APU-05` — les canaux d'événement.

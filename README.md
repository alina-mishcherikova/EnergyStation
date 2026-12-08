# Energy Station

Un jeu d'arcade en 3D réalisé avec Unity. Incarnez un robot chargé de remettre en marche une station d'énergie : récupérez les batteries bleues dans l'arène et rapportez-les au générateur avant la fin du temps.

## Lancer le jeu

1. Ouvrez le dossier `EnergyStation` dans Unity Hub avec **Unity 6000.6.8f1**.
2. Ouvrez la scène `Assets/Jeu.unity`.
3. Cliquez sur **Play**.

La scène `Assets/Jeu.unity` est également configurée comme scène de démarrage pour une compilation.

## Commandes

| Action | Commande |
| --- | --- |
| Se déplacer | Flèches directionnelles ou ZQSD |
| Sauter | Espace |
| Recommencer après une défaite | R |

## Règles

- Le robot ne peut porter qu'une batterie bleue à la fois. Touchez-en une pour la ramasser, puis entrez dans la zone du générateur pour la livrer.
- Le premier niveau demande **5 batteries**. Chaque nouveau niveau en demande 5 de plus et remet le chronomètre à **90 secondes**.
- Les batteries bleues changent de position au fil du temps. Leur durée de vie est de **10 secondes** ; si l'une disparaît, la suivante apparaît de l'autre côté de l'arène.
- Les batteries rouges sont un piège : les ramasser retire une batterie déjà livrée (si possible) et enlève **20 secondes**.
- Le délai entre les apparitions de batteries bleues diminue à mesure que la partie avance.
- Si le chronomètre atteint zéro, la partie est perdue. Appuyez sur **R** pour recommencer.

La progression du niveau et le temps restant sont affichés à l'écran.

## Contenu du projet

- `Assets/Jeu.unity` : scène jouable.
- `Assets/Scripts/` : déplacement du robot, gestion des batteries, livraisons et progression.
- `Assets/Prefabs/` et `Assets/Resources/` : prefabs des batteries.
- `Assets/Audio/` : effets sonores de ramassage, livraison, victoire et défaite.

Le projet utilise l'Universal Render Pipeline (URP) et le système d'interface Unity UI.

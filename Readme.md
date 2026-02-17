# Projet Unity \- MVC (C\#)

## Présentation
Ce projet Unity est structuré selon un pattern **MVC** \(\*Model\*, \*View\*, \*Controller\*\) afin de séparer :
- La **logique métier** et les données \(\*Models\*\),
- L’**affichage** et l’interface \(\*Views\*\),
- L’**orchestration** et la gestion des actions utilisateur \(\*Controllers\*\).

---

## Structure des dossiers
- [`Assets/2 - Scripting/Controllers/`](Assets/2%20-%20Scripting/Controllers) : classes qui pilotent le flux du jeu, relient modèles et vues.
- [`Assets/2 - Scripting/Models/`](Assets/2%20-%20Scripting/Models) : données et logique du jeu \(\(état\) board, inventaire, cartes, etc.\).
- [`Assets/2 - Scripting/Views/`](Assets/2%20-%20Scripting/Views) : scripts liés à l’affichage, à l’UI et à la représentation des objets.
- [`Assets/2 - Scripting/Menu/`](Assets/2%20-%20Scripting/Menu) : scripts liés à la navigation et aux scènes de menu.
- [`Assets/2 - Scripting/Models/CardGenerator/`](Assets/2%20-%20Scripting/Models/CardGenerator) : données et génération/configuration des cartes.

---

## Fichiers MVC clés \(>= 8\)

### Controllers \(\*C\*\)
1. [`Assets/2 - Scripting/Controllers/GameController.cs`](Assets/2%20-%20Scripting/Controllers/GameController.cs)  
   Contrôleur principal : coordonne la partie, le déroulement global et les interactions entre modèles/vues.

2. [`Assets/2 - Scripting/Controllers/BoardController.cs`](Assets/2%20-%20Scripting/Controllers/BoardController.cs)  
   Gère la logique de plateau : navigation, sélection, actions sur les cases, synchronisation board \(\*Model\*\) / board \(\*View\*\).

3. [`Assets/2 - Scripting/Controllers/InventoryController.cs`](Assets/2%20-%20Scripting/Controllers/InventoryController.cs)  
   Pilote les actions côté inventaire : gestion des slots, ajout/retrait d’objets ou cartes, mise à jour de l’UI.

4. [`Assets/2 - Scripting/Controllers/SFXManager.cs`](Assets/2%20-%20Scripting/Controllers/SFXManager.cs)  
   Centralise la gestion des effets sonores \(déclenchement, variations, etc.\).

### Models \(\*M\*\)
5. [`Assets/2 - Scripting/Models/GameModel.cs`](Assets/2%20-%20Scripting/Models/GameModel.cs)  
   Représente l’état global de la partie \(données persistantes pendant une session, états clés\).

6. [`Assets/2 - Scripting/Models/BoardModel.cs`](Assets/2%20-%20Scripting/Models/BoardModel.cs)  
   Données du plateau : collection de cases, état du board, informations nécessaires au gameplay.

7. [`Assets/2 - Scripting/Models/InventoryModel.cs`](Assets/2%20-%20Scripting/Models/InventoryModel.cs)  
   Données d’inventaire : slots, contenu, règles de stockage, état courant.

8. [`Assets/2 - Scripting/Models/CardModel.cs`](Assets/2%20-%20Scripting/Models/CardModel.cs)  
   Modèle d’une carte : statistiques, type, propriétés nécessaires au gameplay.

9. [`Assets/2 - Scripting/Models/CaseModel.cs`](Assets/2%20-%20Scripting/Models/CaseModel.cs)  
   Modèle d’une case du plateau : contenu, état, interactions possibles.

### Views \(\*V\*\)
10. [`Assets/2 - Scripting/Views/GameView.cs`](Assets/2%20-%20Scripting/Views/GameView.cs)  
    Vue principale : affichage des informations de partie, liaison UI & mises à jour visuelles globales.

11. [`Assets/2 - Scripting/Views/BoardView.cs`](Assets/2%20-%20Scripting/Views/BoardView.cs)  
    Représentation du plateau : instanciation/rafraîchissement visuel, feedback utilisateur.

12. [`Assets/2 - Scripting/Views/InventoryView.cs`](Assets/2%20-%20Scripting/Views/InventoryView.cs)  
    Affichage de l’inventaire : slots, rafraîchissement UI, présentation du contenu.

13. [`Assets/2 - Scripting/Views/CardView.cs`](Assets/2%20-%20Scripting/Views/CardView.cs)  
    Affichage d’une carte : texte, icônes, stats, état sélectionné, etc.

---

## Autres fichiers utiles
- [`Assets/2 - Scripting/Menu/LoadScene.cs`](Assets/2%20-%20Scripting/Menu/LoadScene.cs) : chargement de scènes.
- [`Assets/2 - Scripting/Menu/MenuScript.cs`](Assets/2%20-%20Scripting/Menu/MenuScript.cs) : logique UI du menu.
- [`Assets/2 - Scripting/RandomWheelSound.cs`](Assets/2%20-%20Scripting/RandomWheelSound.cs) : variation/rotation de sons \(utilitaire audio\).
- [`Assets/2 - Scripting/Models/CardGenerator/CardData.cs`](Assets/2%20-%20Scripting/Models/CardGenerator/CardData.cs) : données ScriptableObject pour cartes.

---

## Emplacement
- Scripts : [`Assets/2 - Scripting/`](Assets/2%20-%20Scripting)
- MVC : [`Controllers/`](Assets/2%20-%20Scripting/Controllers), [`Models/`](Assets/2%20-%20Scripting/Models), [`Views/`](Assets/2%20-%20Scripting/Views)

---

## Drive
- [Accès au builds](https://drive.google.com/drive/folders/1OgEDl1a7kcICvo0Ez2h0cWQVYzObUFnV?usp=sharing)

---

**Feedbacks prof**
Le projet présente une très bonne maîtrise du MVC. Vous avez su l’intégrer de manière cohérente et pertinente à travers de nombreuses classes, avec une architecture propre et lisible. Cette approche témoigne d’une réelle compréhension du modèle et d’une bonne capacité à l’appliquer dans un contexte concret.
Le jeu est également agréable à prendre en main, avec une expérience globalement fluide. Quelques feedbacks supplémentaires auraient permis d’améliorer encore le ressenti utilisateur, mais l’ensemble reste très solide. Le travail réalisé sur le code est particulièrement notable et constitue un vrai point fort du projet.

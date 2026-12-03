# Prompt ChatGPT — diagramme de classes

Copie le prompt ci-dessous dans ChatGPT avec le code source du projet.

```text
Tu es un analyste UML spécialisé en C# et Windows Forms. Analyse le code source fourni et produis un diagramme de classes fidèle à l'implémentation réelle.

Projet : application C# de gestion de vente, organisée en namespaces Model, Controller et projetGestionVente.

Consignes :
1. Analyse les fichiers .cs du projet, notamment les dossiers Model, Controller et projetGestionVente. Ignore bin, obj et les fichiers générés.
2. Repère les classes, interfaces, enums, propriétés importantes, méthodes publiques utiles et relations réellement visibles dans le code.
3. Inclus les modèles métier (par exemple Facture, LigneFacture, Devis, LigneDevis, TVA, BonAchat, BonEntree, Inventaire, Produit, Client, Utilisateur et Role), leurs contrôleurs, Session et les formulaires principaux lorsqu'ils apportent une relation utile.
4. Montre les associations, compositions, héritages et dépendances avec des cardinalités seulement lorsqu'elles sont confirmées par le code ou le schéma SQL fourni. N'invente aucune relation.
5. Pour les accès à la base, utilise les requêtes SQL du code comme preuve. Indique les tables SQL utilisées lorsqu'elles sont pertinentes. Le schéma SQL Devis doit être considéré comme conditionnel tant que la migration sql/CreateDevisTables.sql n'a pas été exécutée.
6. Ne dessine pas tous les contrôles WinForms. Représente un formulaire comme une classe et montre seulement ses dépendances vers les contrôleurs ou modèles.
7. Si une relation ou un type SQL est incertain, signale-le dans une courte section « À confirmer » plutôt que de le deviner.

Format attendu :
- D'abord un diagramme Mermaid utilisant `classDiagram`, séparé en packages ou namespaces Model, Controller et projetGestionVente.
- Ajoute les attributs et opérations les plus utiles, avec visibilité (+ public, - private) et types C# quand ils sont connus.
- Utilise des cardinalités UML cohérentes et ajoute une légende courte pour les relations.
- Ensuite, donne un résumé concis des principales relations métier et des éventuelles incertitudes.
- Vérifie que le Mermaid est valide et peut être collé tel quel dans un visualiseur Mermaid.
```

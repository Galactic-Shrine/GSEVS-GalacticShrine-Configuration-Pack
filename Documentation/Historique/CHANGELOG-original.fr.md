# Changelog

Toutes les modifications notables du dépôt `GSEVS-GalacticShrine-Configuration-Pack` doivent être documentées dans ce fichier.

Format inspiré de [Keep a Changelog](https://keepachangelog.com/fr/1.1.0/).
Ce projet utilise une logique de versionnement alignée sur les versions d'assembly du projet `.csproj`.

---

## [1.0.0.3] - 2026-07-04

### Résumé

Cette version initialise l’intégration entre `GalacticShrine.Configuration` et `GalacticShrine.Pack` pour convertir les manifestes `GsP` vers et depuis `GsC`.

### Dépôt

- Projet `GalacticShrine.Configuration.Pack` : dépôt `GSEVS-GalacticShrine-Configuration-Pack`.
- Modèle cible : une DLL = un dépôt GitHub dédié.

### Dépendances projet

- `GalacticShrine.Configuration`
- `GalacticShrine.Pack`
- `GalacticShrine`

### Ajouté

- Ajout de `ManifesteGsPDepuisGsC`.
- Ajout de `ManifesteGsPEnGsC`.
- Ajout de la conversion entre manifeste `GsP` et structure `GsC`.

### Notes

- Première entrée de changelog créée à partir de l’état réel de l’archive récente.
- Les changements antérieurs éventuels ne sont pas détaillés dans ce dépôt.

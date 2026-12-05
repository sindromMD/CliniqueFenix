# Clinique_2000

Clinique 2000 est un projet à but non lucratif qui a comme objectif de complémenter le service existant Bonjour-santé et qui permettra de s’inscrire à distance pour une clinique sans rendez-vous.

## Configuration des services

Fournissez les identifiants de services uniquement dans la configuration serveur de l'environnement de déploiement; ne les ajoutez pas au dépôt ni aux scripts exécutés dans le navigateur.

| Variable d'environnement | Utilisation |
| --- | --- |
| `GoogleKeys__ClientId` | Connexion Google |
| `GoogleKeys__ClientSecret` | Connexion Google |
| `EmailHost` | Serveur SMTP |
| `EmailUsername` | Compte SMTP |
| `EmailPassword` | Mot de passe SMTP |
| `ClickSend__Username` | Compte ClickSend |
| `ClickSend__Password` | Mot de passe ClickSend |

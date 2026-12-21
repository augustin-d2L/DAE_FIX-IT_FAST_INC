# Rapport de Fonctionnalité supplémentaire : Notifications selon le rôle

## Besoin

Avant, il fallait surveiller ses listes pour savoir qu'un ticket nous revenait ou qu'un nouveau attendait dans le pool. Maintenant y'a une cloche avec un compteur dans le header des 3 pages d'accueil (tech, chef d'équipe, admin).

## Solution

| Qui | Notifs |
|---|---|
| N1, N2 | ticket renvoyé par le niveau d'en haut |
| N2 (son département), N3 | nouveau ticket dans le pool |
| Tech assigné | ticket qui a dépassé son délai |
| Chef d'équipe | ping-pong (3 changements de niveau en 48 h), ticket bloqué (rien depuis 24 h) |
| Admin | stats en dehors de la normal (2x plus ou moins de tickets que la moyenne), compte inactif 14 jours |

## Fonctionnement

- **Escalade / renvoi** :

 les notifs sont ajoutées dans le même `SaveChanges` que l'escalade.

- **Le reste (délais, bloqué, stats...)** : 

Une vérification se fait aux 60 s pour les notifications de l'user connecté. Un `DedupKey` empêche de recréer la même notif.

- **Tout marquer comme lu** = Équivalent de supprimer. 

La clé est gardée pour éviter que le scan la recrée 60s dplus tard

Fichiers : `Notification`, `DismissedNotification`, `NotificationType`, `NotificationConfig`, `NotificationService`, `NotificationScanner`, `NotificationBellVM`, `NotificationBell.xaml`, `DemoSeeder.Notifications` Migration : `AddNotifications`.

## Erreurs et corrections

- **Count de la cloche** : on voyait juste un point rouge, le `Badged` se faisait couper dans le PopupBox ce qui nous empêchait de voir le nombre de notifications en attente. Remplacé par un `Border` au lieu d'un `Badged Material-design`.
- **Ambition** : J'ai vu la demande supplémentaire individuelle légèrement trop grosse et j'envisageais auparavant d'implémenter une quinzaine de notifications diverse. Je me suis ravisé en voyant l'ampleur et le nombre de petites modifications diverses qui ont pris plus de temps que prévu.
- **Migration** appliquée sur la BD d'une autre personne plutôt que la mienne. J'ai dû annuler mon Update-Database et refaire ma migration en changeant le appsettings.

## Limites

- Les scans roulent juste quand la personne est connectée.
- `LastLoginAt` vide pour les comptes pas reconnectés depuis la migration → pas de notif "inactif" pour eux.
- `DismissedNotifications` est jamais vidée et pourrait probablement overload dans un avenir lointain

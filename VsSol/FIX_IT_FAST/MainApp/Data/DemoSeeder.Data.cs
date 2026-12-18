namespace MainApp.Data.Context
{
    // textes et données de base pour DemoSeeder (scénarios de billets, compagnies, clients, employés)
    public partial class DemoSeeder
    {
        #region Scénarios

        // Urgency = poids par id d'urgence [1 Urgent, 2 Moyen, 3 Élevé, 4 Faible]
        // P1 = chance que le N1 règle, P3 = chance que le N2 monte au N3, HoldRate = chance d'attente (pièce, fournisseur)
        // n1/n2/n3 = étapes dans l'ordre, *Fix = action de résolution, Esc* = note d'escalade
        private static readonly Scenario[] Scenarios =
        [
            // Réseau
            new()
            {
                Key = "net-poste", District = 1, Weight = 5, Urgency = [1, 6, 2, 3], P1 = 0.75,
                Titles = [
                    "Pas d'accès Internet sur un poste",
                    "Poste sans connexion réseau"
                ],
                Descs = [
                    "{prenom} n'a plus Internet sur {poste} depuis ce matin. Les autres postes du bureau fonctionnent. Icône réseau avec un X jaune.",
                    "Le poste {poste} affiche « Aucun accès Internet ». Redémarré une fois par le client, même résultat."
                ],
                N1 = [
                    "Vérifié le câble réseau avec le client : bien branché au mur et au poste.",
                    "ipconfig : adresse en 169.254.x.x, le poste ne reçoit pas d'adresse du DHCP.",
                    "Session à distance impossible, guidé le client par téléphone."
                ],
                N1Fix = [
                    "Câble réseau abîmé sous le bureau. Client a pris le câble du poste libre, adresse reçue et Internet revenu.",
                    "ipconfig /release et /renew, puis redémarrage de la carte réseau. Adresse reçue, navigation OK."
                ],
                Esc1 = [
                    "Le poste ne reçoit pas d'adresse même avec un autre câble. Probablement le port du commutateur, à vérifier par le N2."
                ],
                N2 = [
                    "Connexion au commutateur : port {n} en erreur (CRC élevé).",
                    "Déplacé le poste sur un port libre pour tester."
                ],
                N2Fix = [
                    "Port {n} du commutateur défectueux. Poste déplacé sur le port 18, étiquette mise à jour. Connexion stable."
                ],
                Esc2 = [
                    "Plusieurs ports du commutateur tombent en erreur. Possible problème matériel du commutateur, escaladé au N3."
                ],
                N3 = [
                    "Analyse des journaux du commutateur : redémarrages aléatoires depuis 3 jours.",
                    "Firmware du commutateur mis à jour en dehors des heures."
                ],
                N3Fix = [
                    "Firmware du commutateur mis à jour et bloc d'alimentation remplacé. Aucun port en erreur depuis 24 h."
                ]
            },
            new()
            {
                Key = "net-wifi", District = 1, Weight = 3, Urgency = [0, 5, 3, 3], P1 = 0.35,
                Titles = [
                    "Wi-Fi invités ne fonctionne plus",
                    "Réseau sans fil invités : connexion impossible"
                ],
                Descs = [
                    "Les clients en salle d'attente ne peuvent plus se connecter au Wi-Fi invités. Le mot de passe est accepté mais la connexion reste « sans Internet »."
                ],
                N1 = [
                    "Testé avec le cellulaire de {prenom} : connecté au Wi-Fi invités mais pas d'adresse IP.",
                    "Redémarrage de la borne Wi-Fi par le client, sans effet."
                ],
                N1Fix = [
                    "Borne Wi-Fi débranchée de l'injecteur PoE par le ménage. Rebranchée, les invités se connectent."
                ],
                Esc1 = [
                    "Pas d'adresse IP sur le réseau invités même après redémarrage de la borne. À vérifier côté DHCP/pare-feu."
                ],
                N2 = [
                    "Console du pare-feu : l'étendue DHCP du VLAN invités est pleine ({n}0 baux actifs).",
                    "Baux expirés manuellement pour libérer des adresses."
                ],
                N2Fix = [
                    "Étendue DHCP invités agrandie (/24) et durée des baux réduite à 4 h. Connexions invités fonctionnelles."
                ],
                Esc2 = [
                    "Le VLAN invités perd sa passerelle aléatoirement. Configuration du pare-feu à revoir par le N3."
                ],
                N3 = ["Règle de routage en conflit entre le VLAN invités et le VLAN voix."],
                N3Fix = [
                    "Règles de routage corrigées sur le pare-feu, VLAN invités isolé correctement. Testé sur 3 appareils."
                ]
            },
            new()
            {
                Key = "net-vpn", District = 1, Weight = 3, Urgency = [1, 3, 5, 0], P1 = 0.25, P3 = 0.35,
                Titles = [
                    "VPN qui coupe aux 10 minutes",
                    "Déconnexions VPN en télétravail"
                ],
                Descs = [
                    "Les employés en télétravail se font déconnecter du VPN régulièrement et perdent l'accès aux dossiers partagés. Environ {n} personnes touchées.",
                    "{prenom} doit se reconnecter au VPN plusieurs fois par heure depuis la semaine passée."
                ],
                N1 = [
                    "Client sur la dernière version du client VPN.",
                    "Testé sur le partage de connexion du cellulaire : coupe aussi.",
                    "Redémarrage du poste et du routeur à la maison, même problème."
                ],
                N1Fix = [
                    "Mode économie d'énergie de la carte Wi-Fi désactivé sur le portable. Plus de déconnexion depuis 1 h."
                ],
                Esc1 = [
                    "Touche plusieurs utilisateurs à distance, pas un problème de poste. Escaladé au N2 pour le pare-feu."
                ],
                N2 = [
                    "Journaux du pare-feu : tunnels fermés pour inactivité après 600 s.",
                    "Délai d'inactivité augmenté à 3600 s, en observation."
                ],
                N2Fix = [
                    "Délai d'inactivité du tunnel corrigé (600 s → 3600 s). Utilisateurs confirmés stables toute la journée."
                ],
                Esc2 = [
                    "Les déconnexions continuent malgré le délai corrigé. Soupçon de MTU / renouvellement des clés, escaladé au N3."
                ],
                N3 = [
                    "Capture de paquets : fragmentation sur les connexions des clients avec Internet par câble.",
                    "MTU du tunnel ajusté à 1380, test avec 2 utilisateurs."
                ],
                N3Fix = [
                    "MTU ajusté et durée de vie des clés de phase 2 alignée des deux côtés. Aucune coupure en 48 h de surveillance."
                ]
            },
            new()
            {
                Key = "net-lent", District = 1, Weight = 3, Urgency = [0, 5, 4, 1], P1 = 0.2, P3 = 0.25,
                Titles = [
                    "Lenteur réseau générale au bureau",
                    "Réseau très lent depuis ce matin"
                ],
                Descs = [
                    "Tout le bureau se plaint de lenteur : ouverture des fichiers sur le serveur, courriels, Internet. Ça dure depuis ce matin vers 9 h.",
                    "Transferts de fichiers très lents entre les postes et le serveur. {prenom} dit que c'est pire en après-midi."
                ],
                N1 = [
                    "Test de vitesse sur le poste de {prenom} : 3 Mb/s au lieu de 250 Mb/s.",
                    "Aucune mise à jour en cours sur les postes."
                ],
                N1Fix = [
                    "Un poste téléchargeait une sauvegarde complète vers le nuage. Sauvegarde reportée à 22 h, vitesse revenue."
                ],
                Esc1 = ["Lenteur sur tous les postes, pas un poste isolé. Vérification du réseau nécessaire."],
                N2 = [
                    "Utilisation du lien Internet à 98 % sur le pare-feu.",
                    "Identifié un poste qui sature le lien."
                ],
                N2Fix = [
                    "Boucle réseau causée par un petit commutateur ajouté sous un bureau. Retiré, trafic revenu à la normale."
                ],
                Esc2 = [
                    "Boucles réseau répétées, le protocole spanning tree n'est pas activé partout. Escaladé au N3."
                ],
                N3 = [
                    "Activé le spanning tree (RSTP) sur les 3 commutateurs.",
                    "Ajouté la protection BPDU sur les ports d'accès."
                ],
                N3Fix = [
                    "RSTP et protection BPDU en place sur tout le réseau. Test de boucle volontaire : port bloqué automatiquement."
                ]
            },
            new()
            {
                Key = "net-lecteur", District = 1, Weight = 4, Urgency = [0, 6, 2, 3], P1 = 0.7,
                Titles = [
                    "Lecteur réseau P: inaccessible",
                    "Dossiers partagés introuvables"
                ],
                Descs = [
                    "{prenom} n'a plus accès au lecteur P: sur {poste}. Message « emplacement non disponible ». Les collègues y ont accès."
                ],
                N1 = [
                    "Le lecteur apparaît avec un X rouge dans l'explorateur.",
                    "Le serveur répond au ping depuis le poste."
                ],
                N1Fix = [
                    "Lecteur P: déconnecté puis remappé vers \\\\SRV-FICHIERS\\Partage. Identifiants Windows à jour, accès revenu."
                ],
                Esc1 = [
                    "Le remappage échoue, accès refusé avec les bons identifiants. Probablement les permissions ou la GPO."
                ],
                N2 = ["L'utilisateur n'est plus membre du groupe « Partage-Bureau » dans l'Active Directory."],
                N2Fix = [
                    "Utilisateur rajouté au groupe « Partage-Bureau » (retiré par erreur lors d'un ménage). Lecteur accessible après reconnexion."
                ],
                Esc2 = [
                    "Le serveur de fichiers refuse plusieurs utilisateurs, erreurs de relation d'approbation. Escaladé au N3."
                ],
                N3 = ["Canal sécurisé avec le contrôleur de domaine rompu sur le serveur."],
                N3Fix = [
                    "Canal sécurisé réparé (Reset-ComputerMachinePassword) et serveur redémarré en soirée. Tous les accès OK."
                ]
            },
            new()
            {
                Key = "net-voip", District = 1, Weight = 2, Urgency = [1, 4, 3, 1], P1 = 0.55,
                Titles = [
                    "Téléphone IP sans tonalité",
                    "Poste téléphonique hors service"
                ],
                Descs = [
                    "Le téléphone de la réception affiche « Aucun service ». Impossible de faire ou recevoir des appels sur cette ligne."
                ],
                N1 = [
                    "Téléphone redémarré, reste sur « Enregistrement… ».",
                    "Câble réseau vérifié, voyant du port allumé."
                ],
                N1Fix = [
                    "Téléphone branché sur un port non-PoE après un déménagement de bureau. Remis sur le bon port, ligne fonctionnelle."
                ],
                Esc1 = ["Le téléphone ne s'enregistre pas même sur un port PoE connu. Vérifier le VLAN voix."],
                N2 = ["Le port est dans le VLAN de données au lieu du VLAN voix."],
                N2Fix = [
                    "Port du commutateur remis dans le VLAN voix ({n}0). Téléphone enregistré, appels test entrants et sortants OK."
                ]
            },
            new()
            {
                Key = "net-panne", District = 1, Weight = 2, Urgency = [7, 0, 3, 0], P1 = 0.15, P3 = 0.1,
                Titles = [
                    "Panne Internet complète au bureau",
                    "Plus d'Internet dans tout le bureau"
                ],
                Descs = [
                    "Aucun poste n'a Internet depuis {n}0 minutes. Le téléphone IP ne fonctionne plus non plus. Ça bloque toute l'entreprise.",
                    "Panne complète : pas d'Internet, pas de courriel, pas de téléphone. Le modem du fournisseur a un voyant rouge."
                ],
                N1 = [
                    "Le client confirme : voyant « Internet » rouge sur le modem du fournisseur.",
                    "Redémarrage du modem et du pare-feu par le client, aucun changement."
                ],
                N1Fix = [
                    "Le modem avait été débranché par erreur pendant des travaux. Rebranché, tout est revenu en 5 minutes."
                ],
                Esc1 = [
                    "Panne générale, modem du fournisseur en rouge après redémarrage. Escaladé au N2 pour ouvrir un billet chez le fournisseur."
                ],
                N2 = [
                    "Billet ouvert chez le fournisseur Internet, panne de secteur confirmée.",
                    "Basculé le pare-feu sur le lien 4G de secours."
                ],
                N2Fix = [
                    "Panne de secteur du fournisseur réglée à {n}h30. Lien principal revenu, lien 4G remis en attente. Tout fonctionne."
                ],
                Esc2 = ["Le basculement 4G ne fonctionne pas, configuration du pare-feu à corriger d'urgence."],
                N3 = ["Règle de basculement absente du pare-feu depuis la dernière mise à jour."],
                N3Fix = [
                    "Basculement WAN reconfiguré et testé (débranchement du lien principal : 4G prend le relais en 20 s)."
                ]
            },
            new()
            {
                Key = "net-dns", District = 1, Weight = 1, Urgency = [1, 3, 3, 1], P1 = 0.2, P3 = 0.2,
                Titles = [
                    "Site web de l'entreprise inaccessible",
                    "Le site web affiche une erreur DNS"
                ],
                Descs = [
                    "Le site web de l'entreprise ne s'affiche plus, ni au bureau ni sur les cellulaires. Message « adresse introuvable ». Les clients appellent."
                ],
                N1 = [
                    "Testé depuis notre réseau : même erreur, ce n'est pas le réseau du client.",
                    "Le domaine répond encore pour les courriels."
                ],
                N1Fix = [
                    "Cache DNS du serveur local vidé, le site s'affiche de nouveau au bureau. Le site était correct de l'extérieur."
                ],
                Esc1 = [
                    "Le site est inaccessible de partout. Vérifier les enregistrements DNS chez le registraire."
                ],
                N2 = ["L'enregistrement A du site a été supprimé lors d'un changement chez l'hébergeur."],
                N2Fix = [
                    "Enregistrement A recréé vers l'adresse de l'hébergeur. Propagation vérifiée, site accessible en 30 min."
                ]
            },
            new()
            {
                Key = "net-camera", District = 1, Weight = 1, Urgency = [0, 3, 2, 3], P1 = 0.4, HoldRate = 0.1,
                Hold = "Caméra de remplacement commandée chez le fournisseur, installation à planifier à la réception.",
                Titles = ["Caméra de surveillance hors ligne"],
                Descs = [
                    "La caméra {n} (entrée arrière) n'apparaît plus dans le logiciel d'enregistrement depuis hier soir."
                ],
                N1 = [
                    "Les autres caméras fonctionnent.",
                    "Le client a vérifié : voyant de la caméra éteint."
                ],
                N1Fix = ["Injecteur PoE de la caméra débranché. Rebranché, image revenue dans l'enregistreur."],
                Esc1 = [
                    "Caméra sans alimentation même sur un autre port PoE. Probablement la caméra ou le câble extérieur."
                ],
                N2 = [
                    "Port du commutateur testé avec un autre appareil : OK. Le problème est la caméra ou le câble."
                ],
                N2Fix = ["Connecteur extérieur oxydé refait et protégé. Caméra de retour dans l'enregistreur."]
            },
            // Logiciel
            new()
            {
                Key = "log-outlook", District = 2, Weight = 8, Urgency = [0, 6, 3, 2], P1 = 0.78,
                Titles = [
                    "Outlook ne s'ouvre plus",
                    "Outlook bloqué au chargement du profil"
                ],
                Descs = [
                    "Outlook reste bloqué sur « Chargement du profil » sur {poste}. {prenom} n'a pas accès à ses courriels depuis ce matin.",
                    "Outlook se ferme tout seul à l'ouverture. Le courriel web fonctionne pour {prenom}."
                ],
                N1 = [
                    "Outlook démarré en mode sans échec : s'ouvre correctement.",
                    "Désactivé les compléments un par un.",
                    "Le courriel web fonctionne, le compte n'est pas en cause."
                ],
                N1Fix = [
                    "Complément PDF désactivé, Outlook s'ouvre normalement. Le client a ses courriels.",
                    "Nouveau profil Outlook créé et défini par défaut. Courriels synchronisés, client fonctionnel.",
                    "Réparation rapide d'Office lancée, Outlook s'ouvre maintenant sans problème."
                ],
                Esc1 = [
                    "Nouveau profil et réparation d'Office sans effet. Outlook plante toujours, journaux d'erreurs joints."
                ],
                N2 = [
                    "Fichier OST corrompu de {n},4 Go.",
                    "Désinstallation complète d'Office et réinstallation."
                ],
                N2Fix = ["Fichier OST supprimé et resynchronisé, Office réinstallé proprement. Outlook stable."],
                Esc2 = ["Plante même après réinstallation, erreur liée au module de sécurité. Escaladé au N3."],
                N3 = ["Conflit entre l'antivirus et Outlook identifié dans les journaux d'événements."],
                N3Fix = [
                    "Exclusion ajoutée dans la console antivirus pour le dossier Outlook. Plus de plantage sur les postes touchés."
                ]
            },
            new()
            {
                Key = "log-licence", District = 2, Weight = 3, Urgency = [1, 4, 4, 1], P1 = 0.3,
                Titles = [
                    "Logiciel comptable : erreur de licence",
                    "Sage 50 demande d'activer la licence"
                ],
                Descs = [
                    "Le logiciel comptable affiche « Licence invalide » à l'ouverture. La comptable ne peut pas faire la paie prévue aujourd'hui.",
                    "Message d'activation de licence à l'ouverture de Sage 50 sur {poste} depuis la mise à jour d'hier."
                ],
                N1 = [
                    "Fermé et rouvert le logiciel, même message.",
                    "Numéro de licence vérifié avec le client : correspond au dossier."
                ],
                N1Fix = [
                    "Service de licence arrêté sur le serveur. Redémarré, le logiciel s'ouvre sur tous les postes."
                ],
                Esc1 = ["Licence refusée même avec le service démarré. Vérifier l'activation avec l'éditeur."],
                N2 = [
                    "Contacté le soutien de l'éditeur, licence liée à l'ancien serveur.",
                    "Désactivation de l'ancienne licence par l'éditeur."
                ],
                N2Fix = [
                    "Licence réactivée sur le nouveau serveur avec l'éditeur. Les 3 postes ouvrent le logiciel, paie faite."
                ],
                Esc2 = ["Le gestionnaire de licences plante sur le serveur après la mise à jour. Escaladé au N3."],
                N3 = ["Mise à jour de .NET manquante sur le serveur bloquant le gestionnaire de licences."],
                N3Fix = [
                    "Composants .NET installés et gestionnaire de licences réinstallé. Activation OK, testé sur les postes."
                ]
            },
            new()
            {
                Key = "log-winupdate", District = 2, Weight = 4, Urgency = [0, 5, 2, 4], P1 = 0.6,
                Titles = [
                    "Mise à jour Windows bloquée",
                    "Poste bloqué sur l'écran de mise à jour"
                ],
                Descs = [
                    "{poste} est bloqué sur « Travail sur les mises à jour 35 % » depuis plus de 2 heures. {prenom} n'ose pas l'éteindre.",
                    "La mise à jour Windows échoue en boucle avec l'erreur 0x800f0922 sur {poste}."
                ],
                N1 = [
                    "Attendu 20 minutes avec le client, aucun progrès.",
                    "Redémarrage forcé, retour en arrière des mises à jour."
                ],
                N1Fix = [
                    "Après le redémarrage forcé, Windows a terminé la mise à jour. Poste fonctionnel, client en session.",
                    "Outil de résolution des problèmes Windows Update exécuté, mise à jour installée au 2e essai."
                ],
                Esc1 = [
                    "La mise à jour échoue toujours avec 0x800f0922, partition de récupération possiblement trop petite."
                ],
                N2 = [
                    "Partition de récupération de 450 Mo pleine.",
                    "Partition redimensionnée avec diskpart."
                ],
                N2Fix = [
                    "Partition de récupération agrandie, mise à jour cumulative installée. Poste à jour et stable."
                ]
            },
            new()
            {
                Key = "log-excel", District = 2, Weight = 3, Urgency = [0, 5, 2, 3], P1 = 0.65,
                Titles = [
                    "Excel plante à l'ouverture d'un fichier partagé",
                    "Fichier Excel verrouillé par un autre utilisateur"
                ],
                Descs = [
                    "Excel se ferme quand {prenom} ouvre le fichier de suivi des commandes sur le serveur. Les autres fichiers s'ouvrent.",
                    "Le fichier Excel des horaires est « verrouillé pour modification » alors que personne ne l'a ouvert."
                ],
                N1 = [
                    "Le fichier s'ouvre en lecture seule depuis un autre poste.",
                    "Fichier temporaire ~$ trouvé dans le dossier."
                ],
                N1Fix = [
                    "Fichier temporaire ~$ supprimé, le fichier s'ouvre en modification. Expliqué au client comment fermer proprement.",
                    "Fichier réparé avec Ouvrir et réparer d'Excel, copie de sauvegarde faite avant."
                ],
                Esc1 = [
                    "Fichier corrompu, la réparation d'Excel échoue. Besoin de restaurer une version précédente."
                ],
                N2 = ["Versions précédentes disponibles via les clichés instantanés du serveur."],
                N2Fix = [
                    "Version de 11 h restaurée depuis les clichés instantanés, aucune perte de données selon le client."
                ]
            },
            new()
            {
                Key = "log-teams", District = 2, Weight = 3, Urgency = [0, 5, 2, 3], P1 = 0.85,
                Titles = [
                    "Teams : pas de son en réunion",
                    "Micro non détecté dans Teams"
                ],
                Descs = [
                    "Dans Teams, personne n'entend {prenom} en réunion. Le casque fonctionne dans les autres applications."
                ],
                N1 = [
                    "Test d'appel Teams : aucun son capté.",
                    "Le bon micro est sélectionné dans Windows."
                ],
                N1Fix = [
                    "Teams utilisait le micro de la webcam. Casque sélectionné dans les paramètres Teams, test d'appel OK.",
                    "Accès au micro bloqué dans les paramètres de confidentialité Windows. Autorisé, son OK en réunion."
                ],
                Esc1 = [
                    "Aucun périphérique audio détecté par Teams, pilote audio en erreur dans le gestionnaire de périphériques."
                ],
                N2 = ["Pilote audio désinstallé et réinstallé depuis le site du fabricant."],
                N2Fix = [
                    "Pilote audio du fabricant installé (remplace le pilote générique). Micro et haut-parleurs OK dans Teams."
                ]
            },
            new()
            {
                Key = "log-dossiers", District = 2, Weight = 2, Urgency = [3, 1, 4, 0], P1 = 0.15, P3 = 0.35,
                Titles = [
                    "Logiciel de dossiers patients ne se connecte plus",
                    "Erreur de connexion au serveur de dossiers"
                ],
                Descs = [
                    "Message « Impossible de joindre la base de données » à l'ouverture du logiciel de dossiers patients. Toute la réception est bloquée.",
                    "Le logiciel de dossiers patients affiche « identifiants invalides » pour tout le monde depuis la mise à jour de lundi."
                ],
                N1 = [
                    "Tous les postes ont le même message.",
                    "Le serveur répond au ping."
                ],
                N1Fix = [
                    "Le serveur avait redémarré pendant la nuit et le service de la base n'était pas reparti. Service démarré, accès revenu."
                ],
                Esc1 = [
                    "Base de données inaccessible de tous les postes, service redémarré sans effet. Clinique bloquée."
                ],
                N2 = [
                    "Service SQL démarré mais la base est en mode « récupération ».",
                    "Espace disque du serveur à 99 %."
                ],
                N2Fix = [
                    "Journaux de transactions tronqués après sauvegarde, 40 Go libérés. Base en ligne, réception fonctionnelle."
                ],
                Esc2 = ["Base de données marquée suspecte, risque de perte de données. Escaladé au N3."],
                N3 = [
                    "Vérification d'intégrité de la base (DBCC) : 2 pages corrompues.",
                    "Restauration de la sauvegarde de 6 h sur un serveur de test."
                ],
                N3Fix = [
                    "Base restaurée depuis la sauvegarde de 6 h + journaux, aucune perte. Alerte d'espace disque ajoutée à la surveillance."
                ]
            },
            new()
            {
                Key = "log-pos", District = 2, Weight = 2, Urgency = [5, 0, 3, 0], P1 = 0.2, P3 = 0.3,
                Titles = [
                    "Système de caisse figé pendant le rush",
                    "Point de vente gèle au paiement par carte"
                ],
                Descs = [
                    "La caisse gèle quand on essaie de payer par carte. Ça arrive depuis hier, surtout entre 11 h et 13 h. Les clients font la file.",
                    "Le terminal de paiement ne répond plus au point de vente. Seulement l'argent comptant fonctionne."
                ],
                N1 = [
                    "Redémarrage du point de vente et du terminal, fonctionne 10 minutes puis gèle.",
                    "Le terminal est bien connecté au réseau."
                ],
                N1Fix = [
                    "Câble USB du terminal remplacé par le client avec celui de la 2e caisse. Paiements par carte OK."
                ],
                Esc1 = [
                    "Le gel revient après chaque redémarrage. Problème de pilote du terminal ou du logiciel de caisse."
                ],
                N2 = [
                    "Journaux du logiciel de caisse : délai dépassé avec le terminal.",
                    "Pilote du terminal réinstallé."
                ],
                N2Fix = [
                    "Pilote du terminal mis à jour à la version recommandée par le fournisseur. Aucun gel pendant le dîner."
                ],
                Esc2 = ["Gel persistant, l'éditeur du logiciel de caisse doit intervenir. Escaladé au N3."],
                N3 = ["Billet ouvert chez l'éditeur, correctif disponible pour la version installée."],
                N3Fix = [
                    "Correctif de l'éditeur appliqué sur les 2 caisses après la fermeture. Testé avec 5 transactions par carte."
                ]
            },
            new()
            {
                Key = "log-acrobat", District = 2, Weight = 2, Urgency = [0, 4, 1, 5], P1 = 0.8,
                Titles = [
                    "Adobe Acrobat demande une licence",
                    "Impossible de modifier les PDF"
                ],
                Descs = [
                    "Acrobat affiche « Votre essai est terminé » sur {poste}. {prenom} doit signer des documents aujourd'hui."
                ],
                N1 = ["Le client est connecté avec son compte personnel dans Acrobat."],
                N1Fix = [
                    "Déconnecté du compte personnel et reconnecté avec le compte de l'entreprise. Licence reconnue."
                ],
                Esc1 = ["Aucune licence disponible dans la console d'administration Adobe."],
                N2 = ["Console Adobe : licence assignée à un ancien employé."],
                N2Fix = ["Licence retirée de l'ancien employé et assignée à l'utilisateur. Acrobat activé."]
            },
            new()
            {
                Key = "log-onedrive", District = 2, Weight = 3, Urgency = [0, 5, 2, 4], P1 = 0.7,
                Titles = [
                    "Synchronisation OneDrive en erreur",
                    "Fichiers OneDrive pas à jour"
                ],
                Descs = [
                    "L'icône OneDrive a une croix rouge sur {poste}. Les fichiers modifiés par les collègues n'apparaissent pas chez {prenom}."
                ],
                N1 = [
                    "OneDrive indique « Problèmes de synchronisation » sur {n} fichiers.",
                    "Noms de fichiers avec caractères invalides trouvés."
                ],
                N1Fix = [
                    "Fichiers renommés (caractères # et % retirés) et OneDrive redémarré. Synchronisation terminée.",
                    "OneDrive réinitialisé (onedrive.exe /reset), synchronisation complète en 20 minutes."
                ],
                Esc1 = ["La réinitialisation n'a rien réglé, la bibliothèque SharePoint refuse la synchronisation."],
                N2 = ["Limite de 300 000 fichiers dépassée dans la bibliothèque synchronisée."],
                N2Fix = [
                    "Synchronisation limitée aux dossiers utiles (raccourcis au lieu de toute la bibliothèque). Plus d'erreur."
                ]
            },
            new()
            {
                Key = "log-metier", District = 2, Weight = 2, Urgency = [1, 3, 4, 1], P1 = 0.1, P3 = 0.45,
                Titles = [
                    "Application métier plante après mise à jour Windows",
                    "Logiciel de gestion ne démarre plus"
                ],
                Descs = [
                    "Le logiciel de gestion des commandes plante au démarrage depuis la mise à jour Windows de cette nuit. Utilisé par tout l'entrepôt."
                ],
                N1 = ["Plante sur tous les postes mis à jour, fonctionne sur un poste pas encore à jour."],
                N1Fix = [
                    "Mise à jour KB désinstallée sur le poste du client, logiciel fonctionnel en attendant un correctif."
                ],
                Esc1 = ["Plante sur tous les postes mis à jour. Besoin d'une solution globale."],
                N2 = [
                    "Mise à jour suspendue sur les autres postes via la console.",
                    "Désinstallation de la mise à jour sur les postes touchés."
                ],
                N2Fix = [
                    "Mise à jour retirée et bloquée sur les {n} postes de l'entrepôt. Logiciel fonctionnel partout."
                ],
                Esc2 = [
                    "L'éditeur ne prévoit pas de correctif avant des semaines. Besoin d'une solution de compatibilité."
                ],
                N3 = [
                    "Dépendance à un ancien composant .NET retiré par la mise à jour.",
                    "Test du mode de compatibilité sur un poste pilote."
                ],
                N3Fix = [
                    "Composant .NET 3.5 réactivé et manifeste de compatibilité déployé par GPO. Mise à jour réinstallée, logiciel OK."
                ]
            },
            // Matériel
            new()
            {
                Key = "mat-imprimante", District = 3, Weight = 7, Urgency = [0, 6, 2, 3], P1 = 0.72, HoldRate = 0.1,
                Hold = "Unité de fusion commandée chez le fournisseur, délai de 5 jours ouvrables.",
                Titles = [
                    "Imprimante n'imprime plus",
                    "Imprimante réseau hors ligne",
                    "Bourrage papier à répétition"
                ],
                Descs = [
                    "L'imprimante du comptoir n'apparaît plus sur le réseau depuis ce matin. Redémarrage essayé, même résultat. Impossible d'imprimer les bons de commande.",
                    "Les impressions restent dans la file d'attente sur {poste}. L'imprimante affiche « Prête »."
                ],
                N1 = [
                    "File d'attente vidée et service d'impression redémarré.",
                    "L'imprimante répond au ping.",
                    "Page de configuration imprimée par le client."
                ],
                N1Fix = [
                    "Imprimante avait changé d'adresse IP. Port d'impression mis à jour sur le poste, impression test OK.",
                    "File d'attente bloquée par un document de 300 pages. Supprimé, impressions reprises.",
                    "Rouleau d'entraînement nettoyé avec le client, plus de bourrage sur 20 pages test."
                ],
                Esc1 = [
                    "L'imprimante n'obtient plus d'adresse et le panneau affiche une erreur réseau. À vérifier sur place."
                ],
                N2 = [
                    "Réservation DHCP ajoutée pour l'imprimante.",
                    "Pilote universel installé sur les postes."
                ],
                N2Fix = ["Réservation DHCP créée et pilote mis à jour sur les {n} postes. Impressions OK partout."]
            },
            new()
            {
                Key = "mat-ecran", District = 3, Weight = 4, Urgency = [0, 4, 1, 5], P1 = 0.85,
                Titles = [
                    "Écran externe non détecté",
                    "Deuxième écran noir"
                ],
                Descs = ["Le deuxième écran de {prenom} reste noir avec « Aucun signal ». Il fonctionnait hier."],
                N1 = [
                    "Touche Windows+P testée avec le client.",
                    "Câble HDMI échangé avec celui d'un collègue."
                ],
                N1Fix = [
                    "Câble HDMI défectueux. Le client utilise un câble de remplacement, l'écran s'affiche.",
                    "Écran réglé sur la mauvaise source. Source HDMI choisie, affichage OK."
                ],
                Esc1 = ["Écran noir avec 2 câbles et 2 ports. Écran probablement défectueux."],
                N2 = ["Écran testé sur un autre poste : aucun signal non plus."],
                N2Fix = ["Écran défectueux remplacé par un écran en réserve. Ancien écran envoyé en garantie."]
            },
            new()
            {
                Key = "mat-portable", District = 3, Weight = 3, Urgency = [1, 3, 5, 1], P1 = 0.3, P3 = 0.1, HoldRate = 0.4,
                Hold = "Carte mère en commande chez le fabricant (garantie), prêt d'un portable de remplacement au client.",
                Titles = [
                    "Ordinateur portable ne démarre plus",
                    "Portable écran noir au démarrage"
                ],
                Descs = [
                    "Le portable de {prenom} ne démarre plus : voyant allumé mais écran noir. Il a besoin de ses fichiers pour une rencontre cet après-midi."
                ],
                N1 = [
                    "Réinitialisation matérielle (bouton 30 s) faite avec le client.",
                    "Testé avec un autre chargeur."
                ],
                N1Fix = [
                    "Après la réinitialisation matérielle, le portable a redémarré normalement. Mises à jour du BIOS faites."
                ],
                Esc1 = ["Toujours écran noir, le portable émet des bips. Doit être apporté en atelier."],
                N2 = [
                    "Diagnostic en atelier : 3 bips, erreur de mémoire.",
                    "Barrette de mémoire réinstallée, même erreur."
                ],
                N2Fix = ["Barrette de mémoire remplacée, portable démarre. Fichiers intacts, remis au client."]
            },
            new()
            {
                Key = "mat-sansfil", District = 3, Weight = 3, Urgency = [0, 3, 0, 7], P1 = 0.95,
                Titles = ["Clavier et souris sans fil ne répondent plus"],
                Descs = ["Le clavier et la souris sans fil de {prenom} ne répondent plus, le curseur ne bouge pas."],
                N1 = ["Piles vérifiées avec le client."],
                N1Fix = [
                    "Piles remplacées et récepteur USB branché à l'avant du poste. Tout répond.",
                    "Récepteur USB réappairé avec le logiciel du fabricant. Clavier et souris OK."
                ],
                Esc1 = ["Ensemble défectueux, remplacement à prévoir."],
                N2 = ["Ensemble testé sur un autre poste : ne répond pas non plus."],
                N2Fix = ["Ensemble clavier/souris remplacé par un neuf en réserve."]
            },
            new()
            {
                Key = "mat-disque", District = 3, Weight = 2, Urgency = [1, 3, 4, 1], P1 = 0.25, P3 = 0.1, HoldRate = 0.35,
                Hold = "SSD de remplacement en commande, sauvegarde du poste faite en attendant.",
                Titles = [
                    "Disque dur plein ou bruyant",
                    "Poste très lent, disque à 100 %"
                ],
                Descs = [
                    "{poste} est extrêmement lent et le disque fait un bruit de cliquetis. {prenom} a peur de perdre ses fichiers."
                ],
                N1 = [
                    "Gestionnaire des tâches : disque à 100 % en permanence.",
                    "Fichiers temporaires supprimés, aucun changement."
                ],
                N1Fix = ["Indexation Windows en boucle arrêtée et reconstruite. Disque revenu à 5 %, poste rapide."],
                Esc1 = ["Erreurs SMART sur le disque. Sauvegarde et remplacement à prévoir rapidement."],
                N2 = [
                    "Sauvegarde complète des fichiers du client sur le serveur.",
                    "Clonage du disque vers un SSD neuf."
                ],
                N2Fix = [
                    "Disque remplacé par un SSD de 512 Go, clonage réussi. Poste beaucoup plus rapide, fichiers vérifiés avec le client."
                ]
            },
            new()
            {
                Key = "mat-numeriseur", District = 3, Weight = 2, Urgency = [0, 4, 1, 4], P1 = 0.45,
                Titles = [
                    "Numériseur n'envoie plus par courriel",
                    "Numérisation vers courriel en échec"
                ],
                Descs = [
                    "Le copieur ne peut plus envoyer les numérisations par courriel. Erreur « Échec de l'envoi » sur l'écran."
                ],
                N1 = [
                    "Le copieur imprime et photocopie normalement.",
                    "Mot de passe du compte d'envoi changé la semaine dernière selon le client."
                ],
                N1Fix = ["Mot de passe du compte d'envoi mis à jour dans le copieur. Numérisation test reçue."],
                Esc1 = ["Le fournisseur de courriel refuse l'authentification de base du copieur."],
                N2 = ["Authentification de base désactivée par Microsoft pour SMTP."],
                N2Fix = ["Copieur configuré en relais SMTP via le connecteur Microsoft 365. Numérisations reçues."]
            },
            new()
            {
                Key = "mat-dock", District = 3, Weight = 2, Urgency = [0, 4, 1, 4], P1 = 0.7,
                Titles = ["Station d'accueil USB-C ne fonctionne plus"],
                Descs = [
                    "La station d'accueil ne charge plus le portable et les écrans ne s'affichent plus quand {prenom} branche son portable."
                ],
                N1 = [
                    "Débranché la station d'accueil 30 secondes.",
                    "Testé un autre port USB-C du portable."
                ],
                N1Fix = [
                    "Firmware de la station d'accueil mis à jour avec l'utilitaire du fabricant. Charge et écrans OK."
                ],
                Esc1 = ["Station d'accueil sans alimentation, bloc d'alimentation probablement défectueux."],
                N2 = ["Station testée avec un autre portable et un autre bloc d'alimentation."],
                N2Fix = ["Station d'accueil remplacée (garantie). Testé avec les 2 écrans et la charge."]
            },
            new()
            {
                Key = "mat-raid", District = 3, Weight = 1, Urgency = [4, 0, 5, 0], P1 = 0, P3 = 0.6, HoldRate = 0.1,
                Hold = "Disques compatibles en commande chez le fabricant, livraison prévue sous 48 h.",
                Titles = [
                    "Serveur : alerte disque RAID dégradé",
                    "Alerte matérielle sur le serveur"
                ],
                Descs = [
                    "Le serveur émet des bips et l'alerte de surveillance indique « RAID dégradé ». Le client s'inquiète pour ses données."
                ],
                N1 = ["Alerte de surveillance confirmée : disque {n} en panne dans la grappe RAID 5."],
                N1Fix = ["Fausse alerte après un redémarrage, grappe RAID saine selon la console."],
                Esc1 = [
                    "Disque en panne dans la grappe RAID 5, le serveur fonctionne sans tolérance aux pannes. Urgent."
                ],
                N2 = [
                    "Vérifié la dernière sauvegarde : complète à 2 h cette nuit.",
                    "Disque de remplacement disponible en réserve."
                ],
                N2Fix = ["Disque remplacé à chaud, reconstruction de la grappe terminée en 4 h. RAID sain."],
                Esc2 = ["La reconstruction échoue, un 2e disque montre des erreurs. Escaladé au N3."],
                N3 = [
                    "Sauvegarde vérifiée et testée avant toute intervention.",
                    "Remplacement des 2 disques planifié en soirée."
                ],
                N3Fix = ["2 disques remplacés, grappe reconstruite et cohérence vérifiée. Aucun fichier perdu."]
            },
            new()
            {
                Key = "mat-ups", District = 3, Weight = 1, Urgency = [1, 2, 3, 2], P1 = 0.5, HoldRate = 0.15,
                Hold = "Batterie de remplacement commandée, alarme sonore désactivée en attendant.",
                Titles = ["Onduleur qui sonne en continu"],
                Descs = [
                    "L'onduleur dans la salle des serveurs sonne en continu depuis ce matin. Un voyant de batterie clignote."
                ],
                N1 = ["Le client confirme : voyant « remplacer la batterie »."],
                N1Fix = ["Test automatique de l'onduleur relancé, alarme arrêtée. Batterie à 100 %, à surveiller."],
                Esc1 = ["Batterie de l'onduleur à remplacer."],
                N2 = ["Rapport de l'onduleur : batterie de 4 ans, autonomie de 2 minutes."],
                N2Fix = ["Batterie de l'onduleur remplacée, test d'autonomie de 12 minutes réussi."]
            },
            // Sécurité
            new()
            {
                Key = "sec-phishing", District = 4, Weight = 3, Urgency = [3, 1, 5, 0], P1 = 0.3, P3 = 0.25,
                Titles = [
                    "Courriel d'hameçonnage reçu",
                    "Employé a cliqué sur un lien suspect"
                ],
                Descs = [
                    "Plusieurs employés ont reçu un courriel qui prétend venir de la banque avec un lien suspect. {prenom} a cliqué mais n'a rien entré.",
                    "Courriel « Facture impayée » reçu avec une pièce jointe. {prenom} l'a ouverte avant de se rendre compte que c'était louche."
                ],
                N1 = [
                    "Demandé au client de ne pas supprimer le courriel et de débrancher le câble réseau.",
                    "Analyse antivirus complète lancée."
                ],
                N1Fix = [
                    "Aucune information entrée et analyse antivirus propre. Courriel signalé et supprimé, rappel fait au client."
                ],
                Esc1 = ["Pièce jointe ouverte, risque d'infection. Escaladé au N2 pour analyse et blocage."],
                N2 = [
                    "Courriel bloqué pour toute l'organisation dans le filtre anti-pourriel.",
                    "Recherche du même courriel dans toutes les boîtes : {n} reçus."
                ],
                N2Fix = [
                    "Courriel purgé des {n} boîtes, domaine bloqué. Poste analysé : rien de détecté. Mot de passe changé par précaution."
                ],
                Esc2 = ["Connexion suspecte détectée après le clic. Possible vol d'identifiants, escaladé au N3."],
                N3 = ["Journaux de connexion analysés : tentative depuis l'étranger bloquée par l'AMF."],
                N3Fix = [
                    "Sessions révoquées, mot de passe réinitialisé, AMF revalidée. Aucune donnée consultée selon les journaux."
                ]
            },
            new()
            {
                Key = "sec-compte", District = 4, Weight = 2, Urgency = [6, 0, 3, 0], P1 = 0.05, P3 = 0.5,
                Titles = [
                    "Compte courriel compromis",
                    "Compte envoie des pourriels"
                ],
                Descs = [
                    "Des clients nous disent avoir reçu des courriels bizarres de l'adresse de {prenom}. Il n'a rien envoyé."
                ],
                N1 = [
                    "Courriels envoyés visibles dans les éléments envoyés du compte.",
                    "Mot de passe changé immédiatement avec le client."
                ],
                N1Fix = ["Mot de passe changé et AMF activée. Les envois ont arrêté."],
                Esc1 = ["Compte compromis, envois massifs en cours. Escaladé en urgence."],
                N2 = [
                    "Sessions actives révoquées dans Microsoft 365.",
                    "Règle de transfert malveillante trouvée et supprimée."
                ],
                N2Fix = [
                    "Règle de transfert supprimée, sessions révoquées, AMF forcée. Avis envoyé aux contacts touchés."
                ],
                Esc2 = ["Application malveillante avec consentement OAuth trouvée sur le compte. Escaladé au N3."],
                N3 = [
                    "Application OAuth révoquée et consentement utilisateur bloqué pour l'organisation.",
                    "Audit des autres comptes : aucun autre touché."
                ],
                N3Fix = [
                    "Compte nettoyé, consentements bloqués, alertes de connexion activées. Rapport d'incident envoyé au client."
                ]
            },
            new()
            {
                Key = "sec-antivirus", District = 4, Weight = 3, Urgency = [1, 3, 4, 1], P1 = 0.55,
                Titles = [
                    "Antivirus détecte une menace",
                    "Alerte antivirus sur un poste"
                ],
                Descs = ["L'antivirus de {poste} affiche une alerte « Menace détectée » à chaque démarrage."],
                N1 = [
                    "Menace mise en quarantaine par l'antivirus.",
                    "Analyse complète lancée."
                ],
                N1Fix = [
                    "Logiciel publicitaire installé avec un utilitaire gratuit. Désinstallé, analyse complète propre."
                ],
                Esc1 = ["L'antivirus n'arrive pas à supprimer la menace, elle revient après redémarrage."],
                N2 = [
                    "Analyse hors ligne au démarrage.",
                    "Tâche planifiée malveillante trouvée."
                ],
                N2Fix = [
                    "Tâche planifiée et fichiers supprimés, analyse hors ligne propre. Poste surveillé 48 h, aucune récidive."
                ],
                Esc2 = [
                    "Comportement de rançongiciel détecté (chiffrement de fichiers). Escaladé au N3 en urgence."
                ],
                N3 = [
                    "Poste isolé du réseau.",
                    "Restauration des fichiers chiffrés depuis la sauvegarde."
                ],
                N3Fix = [
                    "Poste réinstallé, {n}0 fichiers restaurés depuis la sauvegarde de la veille. Aucune propagation sur le réseau."
                ]
            },
            new()
            {
                Key = "sec-arnaque", District = 4, Weight = 1, Urgency = [2, 2, 3, 0], P1 = 0.6,
                Titles = ["Fausse alerte de soutien technique"],
                Descs = [
                    "Une fenêtre plein écran dit que l'ordinateur est infecté et demande d'appeler un numéro. {prenom} a appelé et donné l'accès à distance."
                ],
                N1 = [
                    "Accès à distance de l'arnaqueur fermé, logiciel de contrôle désinstallé.",
                    "Poste débranché du réseau."
                ],
                N1Fix = [
                    "Logiciel d'accès à distance retiré, analyse propre, mots de passe changés. Client sensibilisé."
                ],
                Esc1 = ["L'arnaqueur a eu accès pendant 20 minutes. Analyse approfondie nécessaire."],
                N2 = ["Journaux du poste analysés, accès aux dossiers bancaires en ligne."],
                N2Fix = ["Poste réinstallé par précaution, mots de passe changés, banque avisée par le client."]
            },
            new()
            {
                Key = "sec-depart", District = 4, Weight = 2, Urgency = [1, 3, 3, 1], P1 = 0.4,
                Titles = [
                    "Révocation des accès d'un employé",
                    "Départ d'un employé : fermer les accès"
                ],
                Descs = [
                    "Un employé quitte l'entreprise aujourd'hui à 16 h. Il faut désactiver ses accès et transférer ses courriels à son gestionnaire."
                ],
                N1 = ["Liste des accès confirmée avec le client : session, courriel, VPN, logiciel comptable."],
                N1Fix = [
                    "Compte désactivé à 16 h, courriels transférés au gestionnaire, VPN retiré. Confirmé avec le client."
                ],
                Esc1 = ["Accès à des applications externes à retirer, droits d'administration requis."],
                N2 = ["Liste des applications externes obtenue du gestionnaire."],
                N2Fix = ["Comptes désactivés partout, boîte convertie en boîte partagée, licences libérées."]
            },
            new()
            {
                Key = "sec-connexion", District = 4, Weight = 1, Urgency = [2, 1, 4, 0], P1 = 0.2, P3 = 0.2,
                Titles = ["Alerte de connexion inhabituelle"],
                Descs = [
                    "{prenom} a reçu un avis de connexion à son compte depuis un autre pays. Il n'est pas en voyage."
                ],
                N1 = ["Mot de passe changé avec le client."],
                N1Fix = ["Connexion bloquée par l'AMF, mot de passe changé. Aucun accès réussi selon le client."],
                Esc1 = ["Vérification des journaux de connexion nécessaire."],
                N2 = ["Journaux : tentative bloquée, aucune connexion réussie."],
                N2Fix = ["Aucune connexion réussie, accès conditionnel ajouté (Canada seulement)."],
                Esc2 = ["Une connexion réussie depuis l'étranger. Escaladé au N3."],
                N3Fix = [
                    "Sessions révoquées, audit du compte fait, aucune donnée exportée. Accès conditionnel appliqué."
                ]
            },
            new()
            {
                Key = "sec-ssl", District = 4, Weight = 1, Urgency = [2, 1, 4, 0], P1 = 0.1, P3 = 0.2,
                Titles = ["Certificat de sécurité expiré sur le portail"],
                Descs = [
                    "Le portail client affiche « Votre connexion n'est pas privée ». Les clients ne peuvent plus se connecter."
                ],
                N1 = ["Erreur confirmée : certificat expiré hier."],
                N1Fix = ["Certificat déjà renouvelé, cache du navigateur du client vidé. Le portail s'affiche."],
                Esc1 = ["Certificat expiré à renouveler sur le serveur."],
                N2 = ["Renouvellement automatique en échec depuis le changement de DNS."],
                N2Fix = ["Certificat renouvelé et installé, renouvellement automatique corrigé."],
                Esc2 = ["Renouvellement impossible, erreur de validation du domaine. Escaladé au N3."],
                N3Fix = [
                    "Validation DNS configurée, certificat émis et installé. Rappel ajouté 30 jours avant l'expiration."
                ]
            },
            // Utilisateur
            new()
            {
                Key = "usr-mdp", District = 5, Weight = 12, Urgency = [1, 5, 3, 3], P1 = 0.95,
                Titles = [
                    "Mot de passe oublié",
                    "Compte verrouillé",
                    "Réinitialisation de mot de passe"
                ],
                Descs = [
                    "{prenom} a oublié son mot de passe Windows et ne peut pas ouvrir de session sur {poste}.",
                    "Compte de {prenom} verrouillé après plusieurs tentatives. Message « Le compte a été verrouillé »."
                ],
                N1 = [
                    "Identité du client vérifiée (question de sécurité).",
                    "Compte verrouillé confirmé dans l'Active Directory."
                ],
                N1Fix = [
                    "Mot de passe réinitialisé et compte déverrouillé. Le client a ouvert sa session et choisi un nouveau mot de passe.",
                    "Compte déverrouillé. Ancien mot de passe enregistré sur le cellulaire causait le verrouillage, retiré."
                ],
                Esc1 = ["Le compte se reverrouille toutes les 5 minutes. Source du verrouillage à trouver."],
                N2 = ["Journaux du contrôleur de domaine : verrouillage causé par un vieux lecteur réseau mappé."],
                N2Fix = [
                    "Identifiants enregistrés supprimés du gestionnaire d'identification. Plus de verrouillage."
                ]
            },
            new()
            {
                Key = "usr-nouveau", District = 5, Weight = 4, Urgency = [0, 4, 2, 5], P1 = 0.6,
                Titles = [
                    "Création de compte pour un nouvel employé",
                    "Nouvel employé : accès à créer"
                ],
                Descs = [
                    "Nouvel employé qui commence lundi. Il faut un compte Windows, une adresse courriel et l'accès au dossier partagé de son équipe."
                ],
                N1 = [
                    "Informations reçues du client : nom, poste, date d'arrivée.",
                    "Groupe de sécurité de l'équipe confirmé."
                ],
                N1Fix = [
                    "Compte et adresse courriel créés, licence assignée, ajouté au groupe de l'équipe. Mot de passe temporaire transmis au gestionnaire."
                ],
                Esc1 = ["Accès au logiciel comptable et au VPN aussi demandés, droits d'administration requis."],
                N2 = ["Licence du logiciel comptable disponible."],
                N2Fix = ["Accès au logiciel comptable et VPN configurés, guide de connexion envoyé au gestionnaire."]
            },
            new()
            {
                Key = "usr-partage", District = 5, Weight = 3, Urgency = [0, 4, 1, 4], P1 = 0.75,
                Titles = [
                    "Accès à un dossier partagé",
                    "Demande d'accès au dossier de la comptabilité"
                ],
                Descs = [
                    "{prenom} doit avoir accès au dossier « Comptabilité » pour remplacer une collègue en congé. Approuvé par son gestionnaire."
                ],
                N1 = ["Approbation du gestionnaire reçue par courriel."],
                N1Fix = [
                    "Utilisateur ajouté au groupe « Comptabilité-Lecture ». Accès confirmé après fermeture de session."
                ],
                Esc1 = [
                    "Le dossier utilise des permissions directes, pas de groupe. Modification des droits NTFS requise."
                ],
                N2 = ["Permissions du dossier vérifiées : accès donnés directement par utilisateur."],
                N2Fix = ["Groupe créé pour le dossier et permissions nettoyées. Utilisateur ajouté, accès OK."]
            },
            new()
            {
                Key = "usr-cell", District = 5, Weight = 3, Urgency = [0, 3, 1, 6], P1 = 0.85,
                Titles = [
                    "Configuration du courriel sur cellulaire",
                    "Courriel d'entreprise sur iPhone"
                ],
                Descs = [
                    "{prenom} a un nouveau cellulaire et veut recevoir ses courriels et son calendrier du bureau dessus."
                ],
                N1 = ["Application Outlook installée avec le client."],
                N1Fix = [
                    "Compte ajouté dans l'application Outlook, AMF validée. Courriels et calendrier synchronisés."
                ],
                Esc1 = ["Le cellulaire est refusé par la politique de conformité."],
                N2 = ["Appareil non conforme : version d'iOS trop ancienne, mise à jour faite avec le client."],
                N2Fix = ["Cellulaire inscrit dans la gestion des appareils, conforme. Courriels synchronisés."]
            },
            new()
            {
                Key = "usr-amf", District = 5, Weight = 3, Urgency = [1, 4, 3, 2], P1 = 0.8,
                Titles = [
                    "Authentification multifacteur : nouveau téléphone",
                    "Code AMF non reçu"
                ],
                Descs = [
                    "{prenom} a changé de téléphone et ne reçoit plus les demandes d'approbation. Impossible de se connecter au courriel."
                ],
                N1 = ["Identité vérifiée avec le gestionnaire du client."],
                N1Fix = ["Méthodes AMF réinitialisées, le client a enregistré son nouveau téléphone. Connexion OK."],
                Esc1 = ["Aucun droit pour réinitialiser l'AMF de ce compte (administrateur)."],
                N2 = ["Vérification d'identité complétée avec le gestionnaire du client."],
                N2Fix = [
                    "AMF du compte administrateur réinitialisée selon la procédure, nouveau téléphone enregistré."
                ]
            },
            new()
            {
                Key = "usr-signature", District = 5, Weight = 2, Urgency = [0, 2, 0, 8], P1 = 0.9,
                Titles = ["Signature courriel à mettre à jour"],
                Descs = [
                    "La compagnie a changé de logo. Il faut mettre à jour la signature courriel de {n} employés."
                ],
                N1 = ["Nouveau logo reçu du client."],
                N1Fix = [
                    "Signature mise à jour dans Outlook avec le client, modèle envoyé pour les autres employés."
                ],
                Esc1 = ["Demande de signature centralisée pour tout le monde."],
                N2 = ["Modèle de signature HTML préparé avec le nouveau logo."],
                N2Fix = ["Signature centralisée configurée dans Microsoft 365 pour tous les employés."]
            },
            new()
            {
                Key = "usr-boite", District = 5, Weight = 2, Urgency = [0, 4, 2, 3], P1 = 0.8,
                Titles = [
                    "Boîte courriel pleine",
                    "Impossible d'envoyer : boîte pleine"
                ],
                Descs = [
                    "{prenom} reçoit le message « Votre boîte aux lettres est pleine » et ne peut plus envoyer de courriels."
                ],
                N1 = ["Boîte à 49,8 Go sur 50 Go."],
                N1Fix = ["Archivage en ligne activé et éléments supprimés vidés. Boîte à 31 Go, envois OK."],
                Esc1 = ["Archivage requis avec une licence supérieure."],
                N2 = ["Licence actuelle sans archive en ligne, approbation du client obtenue."],
                N2Fix = ["Licence ajustée, archive en ligne activée avec une politique de rétention de 2 ans."]
            },
            new()
            {
                Key = "usr-formation", District = 5, Weight = 2, Urgency = [0, 2, 0, 8], P1 = 0.95,
                Titles = [
                    "Aide pour partager un calendrier",
                    "Question sur l'utilisation de Teams"
                ],
                Descs = [
                    "{prenom} veut partager son calendrier avec son adjointe pour qu'elle puisse gérer ses rendez-vous."
                ],
                N1 = ["Partage d'écran avec le client."],
                N1Fix = [
                    "Délégation du calendrier configurée avec droits de modification. Montré au client comment la gérer."
                ]
            }
        ];

        // textes génériques quand le scénario n'en a pas (ou plus)
        private static readonly Dictionary<string, string[]> Generic = new()
        {
            ["wait"] = [
                "Client absent, message laissé sur sa boîte vocale.",
                "En attente du retour du client pour tester.",
                "Client en rencontre, rappel prévu en après-midi.",
                "Rendez-vous pris avec le client pour la prise en main à distance."
            ],
            ["n2"] = [
                "Prise en main à distance du poste.",
                "Journaux d'événements analysés.",
                "Test fait avec le client, problème reproduit."
            ],
            ["n3"] = [
                "Analyse approfondie en cours.",
                "Test en environnement isolé.",
                "Validation avec le fournisseur."
            ],
            ["back"] = [
                "Retour au N1 : le client doit d'abord faire la manipulation expliquée dans le billet, rien à faire de notre côté.",
                "Retour au N1 : information manquante (numéro de poste et message d'erreur exact). Merci de rappeler le client.",
                "Retour au N1 : demande à faire approuver par le gestionnaire du client avant intervention."
            ],
            ["back3"] = [
                "Retour au N2 : correctif appliqué côté serveur, il reste à valider sur le poste du client.",
                "Retour au N2 : configuration corrigée, finaliser avec le client."
            ],
            ["backfix"] = [
                "Rappelé le client, manipulation faite ensemble. Problème réglé.",
                "Informations obtenues du client et appliquées, tout fonctionne."
            ],
            ["back3fix"] = [
                "Validé avec le client sur son poste, tout fonctionne depuis le correctif.",
                "Finalisé avec le client, testé et confirmé fonctionnel."
            ],
            ["close"] = [
                "Client confirme que tout fonctionne, billet fermé.",
                "Confirmation du client reçue par courriel, fermeture du billet.",
                "Suivi fait avec le client : aucun problème depuis. Fermé."
            ],
            ["linked"] = [
                "Même cause que la panne signalée par un collègue chez le client. Suivi dans le billet principal.",
                "Lié au billet principal de la panne, le client sera avisé à la résolution."
            ],
            ["linkedfix"] = ["Réglé avec la résolution du billet principal, confirmé avec le client."],
            ["hold_res"] = [
                "Pièce reçue et installée, testé avec le client.",
                "Retour reçu, correctif appliqué et testé avec le client."
            ],
            ["vendor"] = [
                "En attente d'un retour du soutien de l'éditeur, billet ouvert de leur côté.",
                "Correctif attendu du fournisseur, le client est avisé du délai.",
                "Intervention planifiée en dehors des heures d'ouverture avec le client."
            ]
        };

        #endregion

        #region Compagnies, clients, employés

        private static readonly CompanySeed[] Companies =
        [
            new(1, "Clinique dentaire des Saguenéens", "1250, boulevard Talbot, Chicoutimi (Québec) G7H 4B6", "CDS", 1.3, ["cliniquesagueneens.ca"]),
            new(2, "Boulangerie Le Fournil inc.", "412, rue Racine Est, Chicoutimi (Québec) G7H 1S8", "FRN", 0.8, ["fournil.ca"]),
            new(3, "Transport Boréal ltée", "2185, rue de la Fonderie, Jonquière (Québec) G7X 7V9", "TRB", 1.4, ["transportboreal.qc.ca", "boreal-logistique.com"]),
            new(4, "Cabinet comptable Morin & Associés", "233, rue Racine Est, bureau 300, Chicoutimi (Québec) G7H 1S5", "MOR", 1.1, ["morincpa.ca"]),
            new(5, "Groupe immobilier Laurentide", "1600, boulevard Saint-Paul, Chicoutimi (Québec) G7J 3Y3", "GIL", 1, ["laurentide-immo.ca", "gilaurentide.com"]),
            new(6, "Quincaillerie Dubuc", "905, boulevard du Saguenay Est, Chicoutimi (Québec) G7H 1G1", "QDB", 0.7, ["quincailleriedubuc.ca"]),
            new(7, "Usinage Précision Jonquière inc.", "3450, rue de l'Énergie, Jonquière (Québec) G7X 0H4", "UPJ", 1.2, ["usinagepj.ca"]),
            new(8, "Résidence Les Jardins du Fjord", "780, rue Bagot, La Baie (Québec) G7B 2N7", "JDF", 0.9, ["jardinsdufjord.ca"]),
            new(9, "Notaires Gauthier Lessard", "520, rue Sacré-Cœur Ouest, Alma (Québec) G8B 1L9", "NGL", 0.6, ["gauthierlessard-notaires.ca"]),
            new(10, "Physio Santé Kénogami", "2340, rue Sainte-Famille, Jonquière (Québec) G7X 4W9", "PSK", 0.5, ["physiokenogami.ca"]),
            new(11, "Garage Fortin Auto", "1015, boulevard Marcotte, Roberval (Québec) G8H 2P1", "GFA", 0.5, ["fortinauto.ca"]),
            new(12, "Coopérative des Bleuetières du Lac", "1720, boulevard Wallberg, Dolbeau-Mistassini (Québec) G8L 1H8", "CBL", 0.6, ["coopbleuets.ca"]),
            new(13, "Hôtel Rivière-Bleue", "455, rue Racine Est, Chicoutimi (Québec) G7H 1T5", "HRB", 0.8, ["hotelrivierebleue.com"]),
            new(14, "Construction Gravel & Fils", "1180, boulevard de l'Industrie, Saint-Félicien (Québec) G8K 2N6", "CGF", 0.7, ["gravelconstruction.ca"])
        ];

        private static readonly ClientSeed[] Clients =
        [
            new(1, 1, "Sylvain Bouchard", "sylvain.bouchard@cliniquesagueneens.ca", 1.5),
            new(2, 1, "Isabelle Lavoie", "isabelle.lavoie@cliniquesagueneens.ca", 2),
            new(3, 1, "Kevin Simard", "kevin.simard@cliniquesagueneens.ca", 0.8),
            new(4, 1, "Josée Harvey", "josee.harvey@cliniquesagueneens.ca", 1),
            new(5, 1, "Annie Girard", "annie.girard@cliniquesagueneens.ca", 0.6),
            new(6, 2, "Marie-Ève Tremblay", "marie-eve.tremblay@fournil.ca", 2),
            new(7, 2, "Jean-Philippe Gagnon", "jean-philippe.gagnon@fournil.ca", 1),
            new(8, 2, "Luc Desbiens", "luc.desbiens@fournil.ca", 0.6),
            new(9, 3, "Nathalie Fortin", "nathalie.fortin@transportboreal.qc.ca", 2.2),
            new(10, 3, "Éric Bélanger", "eric.belanger@transportboreal.qc.ca", 1.5),
            new(11, 3, "Steve Larouche", "steve.larouche@transportboreal.qc.ca", 1),
            new(12, 3, "Guylaine Boivin", "guylaine.boivin@transportboreal.qc.ca", 0.9),
            new(13, 3, "Mathieu Côté", "mathieu.cote@transportboreal.qc.ca", 0.8),
            new(14, 3, "Dany Tremblay", "dany.tremblay@transportboreal.qc.ca", 0.7),
            new(15, 4, "Caroline Morin", "caroline.morin@morincpa.ca", 1.8),
            new(16, 4, "Alexandre Côté", "alexandre.cote@morincpa.ca", 1.2),
            new(17, 4, "Julie Villeneuve", "julie.villeneuve@morincpa.ca", 1),
            new(18, 4, "François Brassard", "francois.brassard@morincpa.ca", 0.7),
            new(19, 4, "Mélissa Ouellet", "melissa.ouellet@morincpa.ca", 0.6),
            new(20, 5, "Philippe Roy", "philippe.roy@laurentide-immo.ca", 1.4),
            new(21, 5, "Sophie Cloutier", "sophie.cloutier@laurentide-immo.ca", 1.6),
            new(22, 5, "Martin Gaudreault", "martin.gaudreault@laurentide-immo.ca", 0.8),
            new(23, 5, "Valérie Potvin", "valerie.potvin@laurentide-immo.ca", 0.7),
            new(24, 6, "Réjean Ouellet", "rejean.ouellet@quincailleriedubuc.ca", 1.5),
            new(25, 6, "Chantal Duchesne", "chantal.duchesne@quincailleriedubuc.ca", 1),
            new(26, 6, "Pascal Bergeron", "pascal.bergeron@quincailleriedubuc.ca", 0.5),
            new(27, 7, "Daniel Maltais", "daniel.maltais@usinagepj.ca", 1.6),
            new(28, 7, "Karine Savard", "karine.savard@usinagepj.ca", 1.4),
            new(29, 7, "Yannick Lapointe", "yannick.lapointe@usinagepj.ca", 1),
            new(30, 7, "Sébastien Gauthier", "sebastien.gauthier@usinagepj.ca", 0.8),
            new(31, 7, "Patrick Dufour", "patrick.dufour@usinagepj.ca", 0.7),
            new(32, 8, "Lise Tremblay", "lise.tremblay@jardinsdufjord.ca", 1.6),
            new(33, 8, "Hélène Bouchard", "helene.bouchard@jardinsdufjord.ca", 1),
            new(34, 8, "Michel Simard", "michel.simard@jardinsdufjord.ca", 0.8),
            new(35, 8, "Nancy Perron", "nancy.perron@jardinsdufjord.ca", 0.7),
            new(36, 9, "Me Geneviève Gauthier", "genevieve.gauthier@gauthierlessard-notaires.ca", 1.2),
            new(37, 9, "Me Olivier Lessard", "olivier.lessard@gauthierlessard-notaires.ca", 0.9),
            new(38, 9, "Sandra Lalancette", "sandra.lalancette@gauthierlessard-notaires.ca", 1),
            new(39, 10, "Marc-André Tremblay", "marc-andre.tremblay@physiokenogami.ca", 1),
            new(40, 10, "Catherine Fillion", "catherine.fillion@physiokenogami.ca", 1.2),
            new(41, 11, "Bruno Fortin", "bruno.fortin@fortinauto.ca", 1.2),
            new(42, 11, "Jessica Bonneau", "jessica.bonneau@fortinauto.ca", 0.9),
            new(43, 12, "Gilles Dallaire", "gilles.dallaire@coopbleuets.ca", 0.9),
            new(44, 12, "Mélanie Boily", "melanie.boily@coopbleuets.ca", 1.2),
            new(45, 12, "Frédéric Néron", "frederic.neron@coopbleuets.ca", 0.7),
            new(46, 13, "Amélie Côté", "amelie.cote@hotelrivierebleue.com", 1.4),
            new(47, 13, "Jonathan Plourde", "jonathan.plourde@hotelrivierebleue.com", 1),
            new(48, 13, "Émilie Hudon", "emilie.hudon@hotelrivierebleue.com", 0.8),
            new(49, 13, "Stéphane Racine", "stephane.racine@hotelrivierebleue.com", 0.6),
            new(50, 14, "Richard Gravel", "richard.gravel@gravelconstruction.ca", 1),
            new(51, 14, "Vincent Gravel", "vincent.gravel@gravelconstruction.ca", 0.8),
            new(52, 14, "Marie-Claude Tremblay", "marie-claude.tremblay@gravelconstruction.ca", 1)
        ];

        // comptes du README (mot de passe = nom d'utilisateur) + collègues nommés
        // Weight = volume de travail, Speed < 1 = plus rapide, Skill = bonus de résolution au N1
        private static readonly EmployeeSeed[] Employees =
        [
            new("1", "Admin", "adminfixit@fix.it", "admin", "1", [], 0, 1, 0),
            new("2", "1", "1@fix.it", "1", "2", [], 1, 1, 0),
            new("3", "2", "2@fix.it", "2", "3", [1, 2, 3], 1, 1, 0),
            new("4", "3", "3@fix.it", "3", "4", [1, 4], 1, 1, 0),
            new("5", "t1", "t1@fix.it", "t1", "5", [], 0, 1, 0),
            new("6", "t2", "t2@fix.it", "t2", "6", [], 0, 1, 0),
            new("7", "t3", "t3@fix.it", "t3", "7", [], 0, 1, 0),
            new("8", "11", "11@fix.it", "11", "2", [], 0.9, 1, 0),
            new("9", "22", "22@fix.it", "22", "3", [4, 5, 1], 0.9, 1.1, 0),
            new("10", "33", "33@fix.it", "33", "4", [2, 3], 0.9, 1.1, 0),
            new("11", "display", "display@fix.it", "display", "8", [], 0, 1, 0),
            new("12", "mtremblay", "melanie.tremblay@fix.it", "mtremblay", "2", [], 1.2, 0.9, 0.06),
            new("13", "jgagnon", "jeremie.gagnon@fix.it", "jgagnon", "2", [], 1, 1, 0.02),
            new("14", "ecote", "emilie.cote@fix.it", "ecote", "2", [], 1.1, 0.95, 0.04),
            new("15", "slavoie", "samuel.lavoie@fix.it", "slavoie", "2", [], 0.6, 1.2, -0.1),
            new("16", "pbouchard", "patrick.bouchard@fix.it", "pbouchard", "3", [1, 3], 1.2, 0.75, 0),
            new("17", "agirard", "audrey.girard@fix.it", "agirard", "3", [2, 5], 1, 0.9, 0),
            new("18", "mpelletier", "maxime.pelletier@fix.it", "mpelletier", "3", [3, 2], 0.9, 1.2, 0),
            new("19", "vsimard", "vanessa.simard@fix.it", "vsimard", "3", [4, 1, 5], 1, 1, 0),
            new("20", "kfortin", "karine.fortin@fix.it", "kfortin", "4", [4, 5], 1.1, 0.8, 0),
            new("21", "olapointe", "olivier.lapointe@fix.it", "olapointe", "4", [2, 1, 3], 1, 0.95, 0)
        ];

        // vacances (jours par rapport à aujourd'hui)
        private static readonly Dictionary<string, (int From, int To)> Absences = new()
        {
            ["17"] = (-62, -53),
            ["21"] = (-27, -23),
            ["13"] = (-40, -36)
        };

        #endregion

        #region Billets scriptés (état garanti pour la démo)

        // étapes : op[:arg]@minutes de travail depuis l'étape d'avant. Margin = minutes de travail entre la dernière étape et maintenant
        // prog, act, wait, hold, up (escalade), take:user, assign:chef>user, back (N2->N1), back3 (N3->N2), fix, resolve, urg:chef>id, title:chef
        private static readonly Script[] Scripts =
        [
            new("log-outlook", "Isabelle Lavoie", 2, "2", ["prog@2", "act@6"], 12),
            new("mat-ecran", "Réjean Ouellet", 4, "2", ["act@5", "wait@4"], 400),
            new("usr-partage", "Julie Villeneuve", 2, "2", ["act@6", "up@3", "assign:6>3@60", "act@20", "back@15"], 300),
            new("net-lent", "Daniel Maltais", 3, "8", ["act@5", "up@4", "take:3@25", "act@30", "act@40"], 200),
            new("log-onedrive", "Sophie Cloutier", 2, "12", ["act@6", "up@3", "assign:6>3@90", "act@45"], 500),
            new("log-pos", "Marie-Ève Tremblay", 1, "13", ["act@3", "act@4", "up@3"], 8),
            new("net-lecteur", "Caroline Morin", 2, "14", ["act@5", "up@3"], 420),
            new("mat-dock", "Amélie Côté", 4, "2", ["act@5", "up@3"], 1300),
            new("sec-antivirus", "Steve Larouche", 3, "8", ["act@4", "act@6", "up@3"], 600),
            new("sec-compte", "Philippe Roy", 1, "12", ["act@3", "up@2", "take:9@10", "act@15", "act@10", "up@5", "take:4@20", "act@40"], 300),
            new("log-metier", "Karine Savard", 3, "13", ["act@5", "up@3", "take:18@40", "act@60", "act@90", "up@10"], 400),
            new("mat-raid", "Nathalie Fortin", 1, "8", ["up@6", "take:18@15", "act@30", "up@10"], 25),
            new("usr-amf", "Lise Tremblay", 2, "8", ["prog@1", "act@4"], 6),
            new("sec-phishing", "Hélène Bouchard", 3, "14", ["act@4", "up@3", "take:9@20", "act@25"], 240),
            new("log-licence", "François Brassard", 3, "2", ["act@5", "up@2", "take:17@30", "act@40", "up@10", "take:10@60", "act@120"], 500),
            new("net-vpn", "Éric Bélanger", 3, "2", ["act@5", "up@3", "take:3@30", "act@40", "act@60", "up@10", "take:4@45", "act@120", "act@180", "back3@10", "fix@30", "resolve@3"], 200),
            new("log-excel", "Mathieu Côté", 2, "15", ["title:5@10", "urg:5>3@5", "act@5", "fix@10", "resolve@2"], 800),
            new("mat-portable", "Sébastien Gauthier", 3, "13", ["act@5", "act@4", "up@3", "take:16@60", "act@40", "act@50", "hold@20"], 4320),
            new("log-pos", "Jonathan Plourde", 3, "2", ["act@3", "up@3", "take:18@25", "act@40", "act@60", "up@10", "take:10@90", "act@120", "hold@30"], 3240),
            new("usr-nouveau", "Sandra Lalancette", 4, "8", ["act@5", "wait@3"], 2160),
            new("mat-disque", "Michel Simard", 2, "14", ["act@5", "act@6", "up@3", "take:18@120", "act@60", "hold@20"], 6480)
        ];

        // panne d'aujourd'hui chez Transport Boréal (2 billets liés s'ajoutent dans Scripted())
        private static readonly Script OutageScript = new("net-panne", "Guylaine Boivin", 1, "2", ["act@3", "act@4", "up@2", "take:16@8", "act@20", "fix@60", "resolve@2"], 40);

        #endregion

        #region Messages à l'admin

        // HoursAgo : il y a combien d'heures le message a été envoyé
        private static readonly MessageSeed[] Messages =
        [
            new("12", "Compte verrouillé après mise à jour",
        "Bonjour, depuis la mise à jour de ce matin mon compte se verrouille après chaque pause. J'ai dû demander à t1 de le débloquer deux fois. Pouvez-vous vérifier les règles de verrouillage?",
        1.5, false),

    new("16", "Accès au département Sécurité",
        "Je reçois de plus en plus de billets de sécurité dans le pool N2 mais je ne peux pas les prendre. Serait-il possible de m'ajouter au département Sécurité?",
        3, false),

    new("14", "Client en double dans la recherche",
        "La cliente Sophie Cloutier apparaît deux fois quand je cherche par courriel. Je ne sais pas lequel choisir à la création du billet.",
        6, false),

    new("20", "Licence de l'outil de diagnostic expirée",
        "La licence de l'outil de diagnostic réseau expire vendredi. Sans elle, les billets matériel N3 vont prendre beaucoup plus de temps. Qui s'occupe du renouvellement?",
        20, true),

    new("13", "Ajouter une urgence « Critique »?",
        "Pour les pannes qui touchent tout un client, « Urgent » ne suffit pas toujours à faire ressortir le billet. Est-ce qu'on pourrait ajouter un niveau au-dessus?",
        26, true),

    new("18", "Images trop lourdes dans les billets",
        "Certains clients envoient des captures de plus de 5 Mo et l'ajout échoue. Est-ce qu'on peut augmenter la limite ou compresser automatiquement?",
        49, false),

    new("15", "Mot de passe oublié",
        "Bonjour, je n'arrive plus à me connecter sur le poste de garde de la fin de semaine. Pouvez-vous réinitialiser mon mot de passe? Merci!",
        74, true),

    new("21", "Erreur en ouvrant un billet lié",
        "En cliquant sur un billet lié depuis l'onglet « Billets liés », l'application affiche parfois « Ticket not found » alors que le billet existe. Ça arrive surtout sur les billets fermés.",
        120, true),
];

        #endregion
    }
}

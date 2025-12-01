# AutoEcole34 - Application de Gestion d'Auto-École

## 📋 Description

AutoEcole34 est une application Windows Forms développée en C# (.NET Framework 4.7.2) permettant la gestion complète d'une auto-école. L'application offre une interface graphique intuitive pour gérer les élèves, les véhicules et les données administratives.

## ✨ Fonctionnalités

### 🎓 Gestion des Élèves
- **Ajout d'élèves** : Création de nouveaux profils d'élèves avec leurs informations personnelles
- **Modification d'élèves** : Mise à jour des données des élèves existants (nom, prénom, adresse, code postal, ville, forfait horaire)
- **Consultation** : Affichage et recherche des élèves dans la base de données
- **Gestion des crédits horaires** : Suivi des forfaits horaires de chaque élève

### 🚗 Gestion des Véhicules
- **Liste des véhicules** : Affichage de tous les véhicules de l'auto-école dans un tableau
- **Modification** : Mise à jour des informations des véhicules
- **Enregistrement** : Sauvegarde des modifications dans la base de données

### 🔐 Authentification
- **Connexion sécurisée** : Système d'authentification avec connexion à la base de données SQL Server
- **Gestion des sessions** : Connexion et déconnexion sécurisées

## 🛠️ Technologies Utilisées

- **Langage** : C# (.NET Framework 4.7.2)
- **Interface** : Windows Forms
- **Base de données** : Microsoft SQL Server
- **Architecture** : Application desktop Windows

## 📦 Prérequis

Pour compiler et exécuter cette application, vous devez avoir :

- **Visual Studio** 2017 ou supérieur (ou Visual Studio Code avec les extensions C#)
- **.NET Framework 4.7.2** ou supérieur
- **SQL Server** (version compatible)
- **Windows** (7 ou supérieur)

## 🚀 Installation

1. **Cloner le dépôt**
   ```bash
   git clone https://github.com/votre-username/AutoEcole34.git
   cd AutoEcole34
   ```

2. **Ouvrir la solution**
   - Ouvrir `AutoEcole34.sln` dans Visual Studio

3. **Configurer la base de données**
   - Créer la base de données SQL Server `SIO1_AutoEcole_Prin`
   - Modifier la chaîne de connexion dans `FrmDemarrage.cs` si nécessaire :
     ```csharp
     string server = "VOTRE_SERVEUR";
     string login = "VOTRE_LOGIN";
     string mdp = "VOTRE_MOT_DE_PASSE";
     ```

4. **Compiler le projet**
   - Appuyer sur `F5` dans Visual Studio ou utiliser `Build > Build Solution`

## 📁 Structure du Projet

```
AutoEcole34/
├── AutoEcole34/
│   ├── FrmConnexion.cs          # Formulaire de connexion
│   ├── FrmDemarrage.cs          # Formulaire principal (MDI)
│   ├── FrmElevesGestion.cs      # Gestion des élèves
│   ├── FrmElevesNouveau.cs      # Ajout d'un nouvel élève
│   ├── FrmListeVehicules.cs     # Liste et gestion des véhicules
│   ├── GestionBDD.cs            # Classe de gestion de la base de données
│   ├── Program.cs               # Point d'entrée de l'application
│   └── Properties/              # Propriétés et ressources
├── AutoEcole34.sln              # Solution Visual Studio
└── README.md                    # Ce fichier
```

## 🔧 Configuration

### Chaîne de Connexion

La chaîne de connexion à la base de données peut être configurée de trois manières :

1. **Dans le fichier App.config** - Configuration centralisée (recommandé)
2. **Dans le code** (FrmDemarrage.cs) - pour un démarrage automatique
3. **Via le formulaire de connexion** (FrmConnexion) - pour une connexion manuelle

**Format de la chaîne de connexion :**
```
Data Source=SERVEUR; Initial Catalog=BASE_DE_DONNEES; User ID=LOGIN; Password=MOT_DE_PASSE
```

**⚠️ Sécurité :** 
- Ne commitez jamais votre fichier `App.config` avec des mots de passe en clair
- Utilisez `App.config.example` comme modèle
- En production, utilisez des variables d'environnement ou un système de gestion de secrets

## 📖 Utilisation

1. **Lancer l'application**
   - Exécuter `AutoEcole34.exe` depuis le dossier `bin/Debug` ou `bin/Release`

2. **Connexion**
   - L'application se connecte automatiquement à la base de données au démarrage
   - Ou utiliser le menu "Connexion" pour se connecter manuellement

3. **Gestion des élèves**
   - Menu "Élèves > Nouveau" : Ajouter un nouvel élève
   - Menu "Élèves > Gestion" : Modifier ou consulter les élèves existants

4. **Gestion des véhicules**
   - Menu "Véhicules > Liste" : Afficher et modifier la liste des véhicules

## 🗄️ Base de Données

L'application utilise une base de données SQL Server avec les tables suivantes :

- **Eleve** : Informations des élèves (id, nom, prénom, adresse, code postal, ville, crédit horaire)
- **Vehicule** : Informations des véhicules de l'auto-école

## 👨‍💻 Développement

### Classes Principales

- **GestionBDD** : Gestion centralisée des connexions et requêtes SQL
- **FrmDemarrage** : Formulaire principal MDI (Multiple Document Interface)
- **FrmElevesGestion** : Logique métier pour la gestion des élèves
- **FrmListeVehicules** : Affichage et modification des véhicules via DataGridView

### Améliorations Futures

- [ ] Implémentation complète de la suppression d'élèves
- [ ] Gestion des leçons de conduite
- [ ] Système de planning
- [ ] Génération de rapports
- [ ] Export des données
- [ ] Amélioration de la sécurité (chiffrement des mots de passe)
- [ ] Migration vers .NET Core/.NET 6+

## 📝 Licence

Ce projet est sous licence MIT. Voir le fichier [LICENSE](LICENSE) pour plus de détails.

Ce projet est un projet éducatif développé dans le cadre d'une formation.

## 👤 Auteur

**Cédric Prin**

## 🤝 Contribution

Les contributions sont les bienvenues ! Consultez le fichier [CONTRIBUTING.md](CONTRIBUTING.md) pour plus d'informations sur comment contribuer au projet.

## 📞 Support

Pour toute question ou problème, veuillez ouvrir une issue sur le dépôt GitHub.

---

**Note** : Ce projet est en développement actif. Certaines fonctionnalités peuvent être incomplètes ou en cours d'implémentation.


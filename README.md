# Mma.Client

> Ce fichier est à compléter par vos soins. Les endroits à compléter sont signalés par des **TODO**

## Description

`Mma.Client` est une application graphique pour consulter les occupations d'une salle de réunion. Elle permet, entre autres choses, de connaître l'occupation actuelle de la salle et de consulter les occupations par jour.

L'application est à déployer sur des écrans tactiles installés devant les accès à la salle de réunion.

## Développer le projet

### Prérequis

Vous devez avoir le SDK .NET 8 installé sur votre machine. Pour récupérer le projet, il est préférable d'avoir un client `git` installé. Enfin, nous vous recommandons d'utiliser un EDI comme Rider ou Visual Studio 2022.

**Fichiers necessaires :**  Vous devez avoir les fichiers suivants comme prérequis :
-  rooms.csv : qui contient la liste de toutes les salles;
- users.csv : qui contient la liste de tous les utilisateurs;

> **NOTE**
> 
> **Repertoire pour les fichiers prérequis :** Tous les fichiers cités ci-haut doivent être dans le repertoire mma-client\Mma.Client.App\Resources.

### Construction

```bash
# Clonez le dépôt
> git clone git@git.helmo.be:students/info/q220224/mma-client.git

> cd mma-client\Mma.Client.App # Accédez au répertoire du projet
> dotnet restore # Installez les dépendances 
> dotnet build # Construisez le projet
> dotnet test # Exécutez les tests unitaires
```

## Utilisation

Placez vous dans le repertoire mma-client\Mma.Client.App de l'application et exécuter l'une des commandes ci-dessous:

**Exécution de l'application avec un fichier calendar.ics :**

- **dotnet run --filePath "Resources/" --idRoom "LB1"** pour exécuter l'application.
> - filePath : est l'option pour définir le repertoire des fichiers prérequis de l'application. Ce repertoire est aussi le lieu ou sera stocké le fichier calendar.ics contenant les reservations.
> - idRoom : est l'option pour définir l'identifiant de la salle dont on souhaite afficher les reservations.
>   - Resources/ : est le chemin du repertoire contenant les fichiers prérequis.
>   - LB1 : est l'identifiant de la salle

**Exécution de l'application avec une base de données :** 
- **dotnet run --connectionString "Server=192.168.132.200;Port=13306;Database=Q220224;User ID=Q220224;Password=0224" --idRoom "LC1".**
> connectionString : est la chaine de connexion à la base de données.
> idRoom : est l'option pour définir l'identifiant de la salle dont on souhaite afficher les reservations.

Tous ces paramètres sont nécessaires sinon, l'application va s'arreter et afficher un méssage d'erreur.

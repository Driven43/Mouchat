Nom : ANDRITIANA Niorenantsoa Fenompitia Fianteherana L3 IDEV FI2301-121

1. ## Technologies

- .NET 9.0 Windows Forms
- MySQL /  (via XAMPP)
.DOTNET 8.0.318 SDK 
XAMPP avec MySQL démarré ;nom  BD : mouchat_db
- **XAMPP avec MySQL démarré** BD : mouchat_db


2. **Initialisez la base de données** 
   
## Base de données

L'application utilise **MySQL** (via XAMPP) pour stocker les données.
La base de données `mouchat_db` est créée automatiquement au premier lancement.

  
   - Ouvrez phpMyAdmin: http://localhost/phpmyadmin
   - Créez une nouvelle base "mouchat_db"
   - Exécutez le script `Database/schema.sql`

4. **Restaurez les dépendances:**
   ```powershell
   dotnet restore
   ```

5. **Compilez le projet:**
   ```powershell
   dotnet build
   ```

6. **Lancez l'application:**
   ```powershell
   dotnet run
   ```
ou lancer automatiquement le Mouchat.exe dans \Mouchat\bin\Debug\net6.0-windows


## Utilisation


 utilisateur qui existe deja : admin 

Utilisez le compte administrateur par défaut :
- **Nom d'utilisateur:** `admin`
- **Mot de passe:** `admin123`


### Créer un nouveau compte

1. Cliquez sur "Créer un compte" sur l'écran de connexion
2. Remplissez le formulaire d'inscription
3. Connectez-vous avec vos nouveaux identifiants


### Ouvrir un fichier reçu

Double-cliquez sur l'icône 📎 du fichier dans la conversation pour l'ouvrir.

### Changer votre statut

1. Utilisez le menu déroulant en haut à gauche
2. Choisissez : En ligne, Absent, Occupé, ou Invisible
3. Votre statut sera visible par les autres utilisateurs



## Structure du projet

```
Mouchat/
├── Data/                      # Repositories et accès base de données
│   ├── DatabaseHelper.cs
│   ├── UserRepository.cs
│   ├── MessageRepository.cs
│   ├── FileTransferRepository.cs
│   └── ActivityLogRepository.cs
├── Models/                    # Modèles de données
│   ├── User.cs
│   ├── Message.cs
│   ├── FileTransfer.cs
│   └── ActivityLog.cs
├── Services/                  # Services métier
│   ├── PasswordHasher.cs
│   ├── LoggingService.cs
│   └── FileTransferService.cs
├── Forms/                     # Interfaces utilisateur
│   ├── LoginForm.cs
│   ├── RegisterForm.cs
│   └── MainChatForm.cs
├── Database/                  # Scripts SQL
│   └── schema.sql
├── Program.cs                 # Point d'entrée
├── App.config                 # Configuration
└── Mouchat.csproj            # Fichier projet
```


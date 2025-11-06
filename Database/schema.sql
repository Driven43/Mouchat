-- Schéma de base de données MySQL pour Mouchat

-- Créer la base de données
CREATE DATABASE IF NOT EXISTS mouchat_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE mouchat_db;

-- Table des utilisateurs
CREATE TABLE IF NOT EXISTS Users (
    UserId INT PRIMARY KEY AUTO_INCREMENT,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Email VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Status VARCHAR(20) DEFAULT 'offline',
    IsOnline TINYINT(1) DEFAULT 0,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    LastSeen DATETIME NULL,
    INDEX idx_username (Username),
    INDEX idx_email (Email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table des messages
CREATE TABLE IF NOT EXISTS Messages (
    MessageId INT PRIMARY KEY AUTO_INCREMENT,
    SenderId INT NOT NULL,
    ReceiverId INT NOT NULL,
    MessageContent TEXT NOT NULL,
    SentAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    IsRead TINYINT(1) DEFAULT 0,
    FOREIGN KEY (SenderId) REFERENCES Users(UserId) ON DELETE CASCADE,
    FOREIGN KEY (ReceiverId) REFERENCES Users(UserId) ON DELETE CASCADE,
    INDEX idx_messages_sender (SenderId),
    INDEX idx_messages_receiver (ReceiverId),
    INDEX idx_messages_sent_at (SentAt)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table des transferts de fichiers
CREATE TABLE IF NOT EXISTS FileTransfers (
    TransferId INT PRIMARY KEY AUTO_INCREMENT,
    SenderId INT NOT NULL,
    ReceiverId INT NOT NULL,
    FileName VARCHAR(255) NOT NULL,
    FilePath VARCHAR(500) NOT NULL,
    FileSize BIGINT NOT NULL,
    TransferredAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    Status VARCHAR(20) DEFAULT 'pending',
    FOREIGN KEY (SenderId) REFERENCES Users(UserId) ON DELETE CASCADE,
    FOREIGN KEY (ReceiverId) REFERENCES Users(UserId) ON DELETE CASCADE,
    INDEX idx_file_transfers_sender (SenderId),
    INDEX idx_file_transfers_receiver (ReceiverId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Table des logs d'activité
CREATE TABLE IF NOT EXISTS ActivityLogs (
    LogId INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    Action VARCHAR(50) NOT NULL,
    Description TEXT,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    INDEX idx_activity_logs_user (UserId),
    INDEX idx_activity_logs_created_at (CreatedAt)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Données de test (utilisateur administrateur par défaut)
INSERT INTO Users (UserId, Username, Email, PasswordHash, FullName, Status, IsOnline)
VALUES (1, 'admin', 'admin@mouchat.com', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'Administrateur', 'online', 1)
ON DUPLICATE KEY UPDATE UserId = UserId;

-- Utilisateurs de test supplémentaires (mot de passe: password123 pour tous)
INSERT INTO Users (UserId, Username, Email, PasswordHash, FullName, Status, IsOnline)
VALUES (2, 'alice', 'alice@mouchat.com', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f', 'Alice Dubois', 'online', 1)
ON DUPLICATE KEY UPDATE UserId = UserId;

INSERT INTO Users (UserId, Username, Email, PasswordHash, FullName, Status, IsOnline)
VALUES (3, 'bob', 'bob@mouchat.com', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f', 'Bob Martin', 'away', 0)
ON DUPLICATE KEY UPDATE UserId = UserId;

INSERT INTO Users (UserId, Username, Email, PasswordHash, FullName, Status, IsOnline)
VALUES (4, 'charlie', 'charlie@mouchat.com', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f', 'Charlie Bernard', 'busy', 1)
ON DUPLICATE KEY UPDATE UserId = UserId;

-- Messages de test entre admin et alice
INSERT INTO Messages (SenderId, ReceiverId, MessageContent, SentAt, IsRead)
VALUES 
(1, 2, 'Bonjour Alice, comment vas-tu ?', '2025-11-05 09:30:00', 1),
(2, 1, 'Salut Admin ! Je vais très bien, merci !', '2025-11-05 09:31:15', 1),
(1, 2, 'Super ! As-tu reçu le fichier que je t''ai envoyé hier ?', '2025-11-05 09:32:00', 1),
(2, 1, 'Oui, je l''ai bien reçu. Merci beaucoup !', '2025-11-05 09:33:30', 0)
ON DUPLICATE KEY UPDATE MessageId = MessageId;

-- Messages de test entre admin et bob
INSERT INTO Messages (SenderId, ReceiverId, MessageContent, SentAt, IsRead)
VALUES 
(1, 3, 'Hey Bob, tu es disponible pour une réunion ?', '2025-11-05 10:15:00', 1),
(3, 1, 'Désolé, je suis occupé en ce moment. On peut se parler plus tard ?', '2025-11-05 10:20:45', 1),
(1, 3, 'Pas de problème, prends ton temps !', '2025-11-05 10:21:30', 0)
ON DUPLICATE KEY UPDATE MessageId = MessageId;

-- Messages de test entre alice et bob
INSERT INTO Messages (SenderId, ReceiverId, MessageContent, SentAt, IsRead)
VALUES 
(2, 3, 'Salut Bob ! Tu viens au déjeuner aujourd''hui ?', '2025-11-05 11:00:00', 1),
(3, 2, 'Oui, bien sûr ! À quelle heure ?', '2025-11-05 11:05:30', 1),
(2, 3, 'Vers 12h30, ça te va ?', '2025-11-05 11:06:15', 0)
ON DUPLICATE KEY UPDATE MessageId = MessageId;

-- Logs d'activité de test
INSERT INTO ActivityLogs (UserId, Action, Description, CreatedAt)
VALUES 
(1, 'login', 'Connexion de l''administrateur', '2025-11-05 08:00:00'),
(2, 'login', 'Connexion d''Alice', '2025-11-05 09:00:00'),
(3, 'login', 'Connexion de Bob', '2025-11-05 09:30:00'),
(1, 'send_message', 'Message envoyé à Alice', '2025-11-05 09:30:00'),
(2, 'send_message', 'Message envoyé à Admin', '2025-11-05 09:31:15'),
(1, 'status_change', 'Changement de statut: En ligne', '2025-11-05 10:00:00')
ON DUPLICATE KEY UPDATE LogId = LogId;

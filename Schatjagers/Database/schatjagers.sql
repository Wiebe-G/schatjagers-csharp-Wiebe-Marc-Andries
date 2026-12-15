-- Schatjagers database (works on MySQL 8+/9 and MariaDB).
-- Safe to run again: nothing is dropped, existing tables are left alone.

CREATE DATABASE IF NOT EXISTS `schatjagers` CHARACTER SET utf8mb4;
USE `schatjagers`;

-- --------------------------------------------------------
-- role: 1 = admin, 2 = speler (see AuthHelper role constants)
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS `role` (
  `id`   int(11)     NOT NULL AUTO_INCREMENT,
  `name` varchar(50) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `role_name` (`name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT IGNORE INTO `role` (`id`, `name`) VALUES
  (1, 'admin'),
  (2, 'speler');

-- --------------------------------------------------------
-- user: password is "salt.hash" from AuthHelper.HashPassword
--       status: 1 = actief, 0 = geblokkeerd
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS `user` (
  `id`       int(11)      NOT NULL AUTO_INCREMENT,
  `role_id`  int(11)      NOT NULL,
  `name`     varchar(255) NOT NULL,
  `email`    varchar(255) NOT NULL,
  `password` varchar(255) NOT NULL,
  `status`   int(11)      NOT NULL DEFAULT 1,
  PRIMARY KEY (`id`),
  UNIQUE KEY `user_name` (`name`),
  UNIQUE KEY `user_email` (`email`),
  KEY `user_role` (`role_id`),
  CONSTRAINT `user_role` FOREIGN KEY (`role_id`) REFERENCES `role` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS `user_address` (
  `id`          int(11)      NOT NULL AUTO_INCREMENT,
  `member_id`   int(11)      NOT NULL,
  `street`      varchar(255) NOT NULL,
  `housenumber` int(11)      NOT NULL,
  `zipcode`     varchar(10)  NOT NULL,
  PRIMARY KEY (`id`),
  KEY `user_address` (`member_id`),
  CONSTRAINT `user_address` FOREIGN KEY (`member_id`) REFERENCES `user` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS `category` (
  `category_id` int(11) NOT NULL AUTO_INCREMENT,
  `name`        text    NOT NULL,
  PRIMARY KEY (`category_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS `find` (
  `id`          int(11) NOT NULL AUTO_INCREMENT,
  `finder_id`   int(11) NOT NULL,
  `category_id` int(11) NOT NULL,
  `location`    text    NOT NULL,
  `description` text    NOT NULL,
  `devices`     text    NOT NULL,
  PRIMARY KEY (`id`),
  KEY `user_finder` (`finder_id`),
  KEY `find_cat` (`category_id`),
  CONSTRAINT `find_cat`    FOREIGN KEY (`category_id`) REFERENCES `category` (`category_id`) ON DELETE CASCADE,
  CONSTRAINT `user_finder` FOREIGN KEY (`finder_id`)   REFERENCES `user` (`id`)              ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- --------------------------------------------------------
-- find_image: one or more pictures (url/path) per find
-- --------------------------------------------------------
CREATE TABLE IF NOT EXISTS `find_image` (
  `id`      int(11) NOT NULL AUTO_INCREMENT,
  `find_id` int(11) NOT NULL,
  `url`     text    NOT NULL,
  PRIMARY KEY (`id`),
  KEY `image_find` (`find_id`),
  CONSTRAINT `image_find` FOREIGN KEY (`find_id`) REFERENCES `find` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

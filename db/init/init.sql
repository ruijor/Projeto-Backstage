-- MySQL Workbench Forward Engineering

SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0;
SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0;
SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';

-- -----------------------------------------------------
-- Schema mydb
-- -----------------------------------------------------
-- -----------------------------------------------------
-- Schema backstage
-- -----------------------------------------------------

-- -----------------------------------------------------
-- Schema backstage
-- -----------------------------------------------------
CREATE SCHEMA IF NOT EXISTS `backstage` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci ;
USE `backstage` ;

-- -----------------------------------------------------
-- Table `backstage`.`band`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`band` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `name` VARCHAR(255) NOT NULL,
  `description` TEXT NULL DEFAULT NULL,
  PRIMARY KEY (`id`))
ENGINE = InnoDB
AUTO_INCREMENT = 5
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`location`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`location` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `district` VARCHAR(255) NULL DEFAULT NULL,
  `municipality` VARCHAR(255) NULL DEFAULT NULL,
  `locality` VARCHAR(255) NULL DEFAULT NULL,
  `postcode` VARCHAR(10) NULL DEFAULT NULL,
  `street` VARCHAR(255) NULL DEFAULT NULL,
  PRIMARY KEY (`id`))
ENGINE = InnoDB
AUTO_INCREMENT = 9
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`user`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`user` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `username` VARCHAR(255) NOT NULL,
  `surname` VARCHAR(255) NULL DEFAULT NULL,
  `age` INT NULL DEFAULT NULL,
  `description` TEXT NULL DEFAULT NULL,
  `location_id` INT NULL DEFAULT NULL,
  `name` VARCHAR(120) NULL DEFAULT NULL,
  `password` VARCHAR(120) NULL DEFAULT NULL,
  `objective` VARCHAR(120) NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `location_id` (`location_id` ASC) VISIBLE,
  CONSTRAINT `user_ibfk_1`
    FOREIGN KEY (`location_id`)
    REFERENCES `backstage`.`location` (`id`))
ENGINE = InnoDB
AUTO_INCREMENT = 4
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`band_meeting`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`band_meeting` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `band_id` INT NULL DEFAULT NULL,
  `created_by` INT NULL DEFAULT NULL,
  `location_id` INT NULL DEFAULT NULL,
  `start_date` DATETIME NULL DEFAULT NULL,
  `end_date` DATETIME NULL DEFAULT NULL,
  `public` TINYINT(1) NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `band_id` (`band_id` ASC) VISIBLE,
  INDEX `created_by` (`created_by` ASC) VISIBLE,
  INDEX `location_id` (`location_id` ASC) VISIBLE,
  CONSTRAINT `band_meeting_ibfk_1`
    FOREIGN KEY (`band_id`)
    REFERENCES `backstage`.`band` (`id`),
  CONSTRAINT `band_meeting_ibfk_2`
    FOREIGN KEY (`created_by`)
    REFERENCES `backstage`.`user` (`id`),
  CONSTRAINT `band_meeting_ibfk_3`
    FOREIGN KEY (`location_id`)
    REFERENCES `backstage`.`location` (`id`))
ENGINE = InnoDB
AUTO_INCREMENT = 7
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`band_members`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`band_members` (
  `band_id` INT NOT NULL,
  `user_id` INT NOT NULL,
  `founder` TINYINT(1) NULL DEFAULT '0',
  PRIMARY KEY (`band_id`, `user_id`),
  INDEX `user_id` (`user_id` ASC) VISIBLE,
  CONSTRAINT `band_members_ibfk_1`
    FOREIGN KEY (`band_id`)
    REFERENCES `backstage`.`band` (`id`),
  CONSTRAINT `band_members_ibfk_2`
    FOREIGN KEY (`user_id`)
    REFERENCES `backstage`.`user` (`id`))
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`band_vacancy`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`band_vacancy` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `band_id` INT NULL DEFAULT NULL,
  `category` VARCHAR(255) NULL DEFAULT NULL,
  `instrument` VARCHAR(255) NULL DEFAULT NULL,
  `genre` VARCHAR(255) NULL DEFAULT NULL,
  `experience` INT NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `band_id` (`band_id` ASC) VISIBLE,
  CONSTRAINT `band_vacancy_ibfk_1`
    FOREIGN KEY (`band_id`)
    REFERENCES `backstage`.`band` (`id`))
ENGINE = InnoDB
AUTO_INCREMENT = 3
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`booking`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`booking` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `entity_id` INT NULL DEFAULT NULL,
  `entity_type` VARCHAR(255) NULL DEFAULT NULL,
  `client_id` INT NULL DEFAULT NULL,
  `start_date` DATETIME NULL DEFAULT NULL,
  `end_date` DATETIME NULL DEFAULT NULL,
  `canceled` TINYINT(1) NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `client_id` (`client_id` ASC) VISIBLE,
  CONSTRAINT `booking_ibfk_1`
    FOREIGN KEY (`client_id`)
    REFERENCES `backstage`.`user` (`id`))
ENGINE = InnoDB
AUTO_INCREMENT = 5
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`event`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`event` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `name` VARCHAR(255) NULL DEFAULT NULL,
  `start_date` DATETIME NULL DEFAULT NULL,
  `end_date` DATETIME NULL DEFAULT NULL,
  `type` VARCHAR(255) NULL DEFAULT NULL,
  `location_id` INT NULL DEFAULT NULL,
  `band_limit` INT NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `location_id` (`location_id` ASC) VISIBLE,
  CONSTRAINT `event_ibfk_1`
    FOREIGN KEY (`location_id`)
    REFERENCES `backstage`.`location` (`id`))
ENGINE = InnoDB
AUTO_INCREMENT = 4
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`event_participant`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`event_participant` (
  `event_id` INT NOT NULL,
  `user_id` INT NOT NULL,
  PRIMARY KEY (`event_id`, `user_id`),
  INDEX `user_id` (`user_id` ASC) VISIBLE,
  CONSTRAINT `event_participant_ibfk_1`
    FOREIGN KEY (`event_id`)
    REFERENCES `backstage`.`event` (`id`),
  CONSTRAINT `event_participant_ibfk_2`
    FOREIGN KEY (`user_id`)
    REFERENCES `backstage`.`user` (`id`))
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`media`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`media` (
  `entity_id` INT NOT NULL,
  `entity_type` VARCHAR(255) NOT NULL,
  `media_type` VARCHAR(255) NOT NULL,
  `name` TEXT NULL DEFAULT NULL,
  `file_data` LONGBLOB NULL DEFAULT NULL,
  PRIMARY KEY (`entity_id`, `entity_type`, `media_type`))
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`message`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`message` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `band_id` INT NULL DEFAULT NULL,
  `user_id` INT NULL DEFAULT NULL,
  `user_recipient` INT NULL DEFAULT NULL,
  `message` TEXT NULL DEFAULT NULL,
  `timestamp` DATETIME NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `band_id` (`band_id` ASC) VISIBLE,
  INDEX `user_id` (`user_id` ASC) VISIBLE,
  INDEX `user_recipient` (`user_recipient` ASC) VISIBLE,
  CONSTRAINT `message_ibfk_1`
    FOREIGN KEY (`band_id`)
    REFERENCES `backstage`.`band` (`id`),
  CONSTRAINT `message_ibfk_2`
    FOREIGN KEY (`user_id`)
    REFERENCES `backstage`.`user` (`id`),
  CONSTRAINT `message_ibfk_3`
    FOREIGN KEY (`user_recipient`)
    REFERENCES `backstage`.`user` (`id`))
ENGINE = InnoDB
AUTO_INCREMENT = 7
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`skills`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`skills` (
  `user_id` INT NOT NULL,
  `category` VARCHAR(255) NOT NULL,
  `instrument` VARCHAR(255) NOT NULL,
  `genre` VARCHAR(255) NULL DEFAULT NULL,
  `experience` INT NULL DEFAULT NULL,
  PRIMARY KEY (`user_id`, `category`, `instrument`),
  CONSTRAINT `skills_ibfk_1`
    FOREIGN KEY (`user_id`)
    REFERENCES `backstage`.`user` (`id`))
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`qualification`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`qualification` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `skill_id` INT NULL DEFAULT NULL,
  `company` VARCHAR(255) NULL DEFAULT NULL,
  `image` TEXT NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `skill_id` (`skill_id` ASC) VISIBLE,
  CONSTRAINT `qualification_ibfk_1`
    FOREIGN KEY (`skill_id`)
    REFERENCES `backstage`.`skills` (`user_id`))
ENGINE = InnoDB
AUTO_INCREMENT = 6
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`rating`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`rating` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `booking_id` INT NULL DEFAULT NULL,
  `rating_score` INT NULL DEFAULT NULL,
  `comment` TEXT NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `booking_id` (`booking_id` ASC) VISIBLE,
  CONSTRAINT `rating_ibfk_1`
    FOREIGN KEY (`booking_id`)
    REFERENCES `backstage`.`booking` (`id`))
ENGINE = InnoDB
AUTO_INCREMENT = 3
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`services`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`services` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `owner` INT NULL DEFAULT NULL,
  `price` DOUBLE NULL DEFAULT NULL,
  `description` TEXT NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `owner` (`owner` ASC) VISIBLE,
  CONSTRAINT `services_ibfk_1`
    FOREIGN KEY (`owner`)
    REFERENCES `backstage`.`user` (`id`))
ENGINE = InnoDB
AUTO_INCREMENT = 3
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`studio`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`studio` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `type` VARCHAR(255) NULL DEFAULT NULL,
  `price_coverage` DOUBLE NULL DEFAULT NULL,
  `location_id` INT NULL DEFAULT NULL,
  `owner` INT NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  INDEX `location_id` (`location_id` ASC) VISIBLE,
  INDEX `owner` (`owner` ASC) VISIBLE,
  CONSTRAINT `studio_ibfk_1`
    FOREIGN KEY (`location_id`)
    REFERENCES `backstage`.`location` (`id`),
  CONSTRAINT `studio_ibfk_2`
    FOREIGN KEY (`owner`)
    REFERENCES `backstage`.`user` (`id`))
ENGINE = InnoDB
AUTO_INCREMENT = 4
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- -----------------------------------------------------
-- Table `backstage`.`vacancy_candidate`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `backstage`.`vacancy_candidate` (
  `vacancy_id` INT NOT NULL,
  `user_id` INT NOT NULL,
  `approved` TINYINT(1) NULL DEFAULT NULL,
  PRIMARY KEY (`vacancy_id`, `user_id`),
  INDEX `user_id` (`user_id` ASC) VISIBLE,
  CONSTRAINT `vacancy_candidate_ibfk_1`
    FOREIGN KEY (`vacancy_id`)
    REFERENCES `backstage`.`band_vacancy` (`id`),
  CONSTRAINT `vacancy_candidate_ibfk_2`
    FOREIGN KEY (`user_id`)
    REFERENCES `backstage`.`user` (`id`))
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


SET SQL_MODE=@OLD_SQL_MODE;
SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS;
SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS;

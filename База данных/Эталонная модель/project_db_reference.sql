CREATE DATABASE  IF NOT EXISTS `electrical store` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;
USE `electrical store`;
-- MySQL dump 10.13  Distrib 8.0.43, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: electrical store
-- ------------------------------------------------------
-- Server version	8.0.43

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `categories`
--

DROP TABLE IF EXISTS `categories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `categories` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) NOT NULL,
  `parent_id` int DEFAULT NULL,
  `description` text,
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `parent_id` (`parent_id`),
  CONSTRAINT `categories_ibfk_1` FOREIGN KEY (`parent_id`) REFERENCES `categories` (`id`) ON DELETE SET NULL
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categories`
--

LOCK TABLES `categories` WRITE;
/*!40000 ALTER TABLE `categories` DISABLE KEYS */;
INSERT INTO `categories` VALUES (1,'Электрооборудование',1,'Основная категория электрооборудования','2026-12-08 22:13:53'),(2,'Кабельная продукция',2,'Провода, кабели, гофра','2026-12-08 22:13:53'),(3,'Освещение',3,'Лампы, светильники, прожекторы','2026-12-08 22:13:53'),(4,'Генераторы',1,'Бензиновые и дизельные генераторы','2026-12-08 22:13:53'),(5,'Стабилизаторы',1,'Стабилизаторы напряжения','2026-12-08 22:13:53'),(6,'Кабель силовой',2,'Кабели ВВГ, АВВГ и др.','2026-12-08 22:13:53'),(7,'Светодиодные лампы',3,'LED лампы различных цоколей','2026-12-08 22:13:53');
/*!40000 ALTER TABLE `categories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `order_items`
--

DROP TABLE IF EXISTS `order_items`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order_items` (
  `id` int NOT NULL AUTO_INCREMENT,
  `order_id` int NOT NULL,
  `product_id` int NOT NULL,
  `quantity` int NOT NULL,
  `unit_price` decimal(10,2) NOT NULL,
  `discount` decimal(10,2) DEFAULT '0.00',
  `total_price` decimal(10,2) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `order_id` (`order_id`),
  KEY `product_id` (`product_id`),
  CONSTRAINT `order_items_ibfk_1` FOREIGN KEY (`order_id`) REFERENCES `orders` (`id`) ON DELETE CASCADE,
  CONSTRAINT `order_items_ibfk_2` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=24 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order_items`
--

LOCK TABLES `order_items` WRITE;
/*!40000 ALTER TABLE `order_items` DISABLE KEYS */;
INSERT INTO `order_items` VALUES (1,1,1,1,35000.00,0.00,35000.00),(2,1,4,1,150.00,0.00,150.00),(3,2,2,1,22000.00,500.00,21500.00),(4,3,3,300,120.00,0.00,36000.00),(5,3,6,100,180.00,0.00,18000.00),(7,4,1,22,35000.00,0.00,770000.00),(8,4,3,8,120.00,0.00,960.00),(9,4,6,7,180.00,0.00,1260.00),(10,5,1,5,35000.00,0.00,175000.00),(11,5,4,6,150.00,0.00,900.00),(12,7,1,5,35000.00,0.00,175000.00),(13,7,4,6,150.00,0.00,900.00),(14,12,1,5,35000.00,0.00,175000.00),(15,12,4,6,150.00,0.00,900.00),(16,17,1,5,35000.00,0.00,175000.00),(17,17,4,6,150.00,0.00,900.00),(18,17,6,6,180.00,0.00,1080.00),(19,17,3,5,120.00,0.00,600.00),(22,45,1,4,25000.00,0.00,100000.00),(23,45,11,5,65.00,0.00,325.00);
/*!40000 ALTER TABLE `order_items` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orders`
--

DROP TABLE IF EXISTS `orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orders` (
  `id` int NOT NULL AUTO_INCREMENT,
  `order_number` varchar(50) NOT NULL,
  `customer_name` varchar(150) NOT NULL,
  `customer_phone` varchar(20) DEFAULT NULL,
  `customer_email` varchar(100) DEFAULT NULL,
  `seller_id` int DEFAULT NULL,
  `status` enum('new','processing','shipped','delivered','cancelled') DEFAULT 'new',
  `total_amount` decimal(12,2) DEFAULT '0.00',
  `discount_amount` decimal(12,2) DEFAULT '0.00',
  `payment_method` enum('cash','card','online','bank_transfer') DEFAULT 'card',
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `order_number` (`order_number`),
  KEY `seller_id` (`seller_id`),
  CONSTRAINT `orders_ibfk_1` FOREIGN KEY (`seller_id`) REFERENCES `users` (`id`) ON DELETE SET NULL
) ENGINE=InnoDB AUTO_INCREMENT=51 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orders`
--

LOCK TABLES `orders` WRITE;
/*!40000 ALTER TABLE `orders` DISABLE KEYS */;
INSERT INTO `orders` VALUES (1,'ORD-2023-0004','Смирнов Алексей Петрович','+7 (901) 111-22-33','smirnov@mail.ru',2,'delivered',12500.00,625.00,'card','2023-10-10 07:00:00','2026-12-10 15:53:44'),(2,'ORD-2023-0005','ООО \"Ромашка\"','+7 (495) 222-33-44','info@romashka.ru',2,'delivered',45000.00,9000.00,'bank_transfer','2023-10-11 11:30:00','2026-12-10 15:53:44'),(3,'ORD-2023-0006','Козлова Мария Ивановна','+7 (911) 333-44-55',NULL,2,'cancelled',1500.00,0.00,'cash','2023-10-12 06:15:00','2026-12-10 15:53:44'),(4,'ORD-2023-0007','ИП Соколов А.А.','+7 (903) 444-55-66','sokolov@mail.ru',1,'delivered',8900.00,0.00,'card','2023-10-15 08:20:00','2026-12-10 15:53:44'),(5,'ORD-2023-0008','Волкова Елена Сергеевна','+7 (921) 555-66-77','volkova@yandex.ru',2,'shipped',3200.00,160.00,'online','2023-10-18 13:45:00','2026-12-10 15:53:44'),(6,'ORD-2023-0009','ООО \"СтройГарант\"','+7 (812) 666-77-88','order@stroygarant.ru',4,'delivered',120000.00,24000.00,'bank_transfer','2023-10-20 07:10:00','2026-12-10 15:53:44'),(7,'ORD-2023-0010','Павлов Дмитрий Олегович','+7 (999) 777-88-99',NULL,2,'delivered',5400.00,270.00,'cash','2023-10-22 09:00:00','2026-12-10 15:53:44'),(8,'ORD-2023-0011','Сидорова Анна Владимировна','+7 (916) 888-99-00','sidorova@mail.ru',2,'cancelled',850.00,0.00,'card','2023-10-25 12:30:00','2026-12-10 15:53:44'),(9,'ORD-2023-0012','ООО \"ЭлектроМонтаж\"','+7 (495) 999-00-11','info@elmont.ru',1,'delivered',250000.00,50000.00,'bank_transfer','2023-10-28 06:00:00','2026-12-10 15:53:44'),(10,'ORD-2023-0013','Михайлов Игорь Петрович','+7 (905) 123-45-67',NULL,2,'shipped',7800.00,390.00,'card','2023-11-02 11:20:00','2026-12-10 15:53:44'),(11,'ORD-2023-0014','Кузнецова Ольга Дмитриевна','+7 (926) 234-56-78','olga.k@mail.ru',2,'delivered',2100.00,105.00,'online','2023-11-05 08:40:00','2026-12-10 15:53:44'),(12,'ORD-2023-0015','ООО \"ТеплоДом\"','+7 (812) 345-67-89','teplodom@mail.ru',4,'processing',56000.00,5600.00,'bank_transfer','2023-11-08 07:15:00','2026-12-10 15:53:44'),(13,'ORD-2023-0016','Никитин Сергей Владимирович','+7 (910) 456-78-90',NULL,2,'new',12000.00,600.00,'cash','2023-11-12 13:00:00','2026-12-10 15:53:44'),(14,'ORD-2023-0017','ООО \"Кабель-Сити\"','+7 (495) 567-89-01','sales@cablecity.ru',1,'delivered',78000.00,15600.00,'bank_transfer','2023-11-15 09:30:00','2026-12-10 15:53:44'),(15,'ORD-2023-0018','Петрова Наталья Алексеевна','+7 (903) 678-90-12','petrova@yandex.ru',2,'shipped',4300.00,0.00,'card','2023-11-18 06:45:00','2026-12-10 15:53:44'),(16,'ORD-2023-0019','ООО \"МонтажСервис\"','+7 (812) 789-01-23','montazh@mail.ru',4,'delivered',15000.00,1500.00,'card','2023-11-22 11:10:00','2026-12-10 15:53:44'),(17,'ORD-2023-0020','Смирнова Ирина Викторовна','+7 (911) 890-12-34',NULL,2,'new',1800.00,0.00,'cash','2023-11-25 07:30:00','2026-12-10 15:53:44'),(18,'ORD-2023-0021','ООО \"СветоСила\"','+7 (495) 901-23-45','info@svetosila.ru',1,'delivered',320000.00,64000.00,'bank_transfer','2023-11-28 08:00:00','2026-12-10 15:53:44'),(19,'ORD-2023-0022','Иванов Иван Иванович','+7 (926) 012-34-56','ivanov@mail.ru',2,'cancelled',25000.00,0.00,'online','2023-12-01 12:20:00','2026-12-10 15:53:44'),(20,'ORD-2023-0023','ООО \"ГарантСтрой\"','+7 (812) 123-45-67','garant@mail.ru',4,'delivered',9500.00,475.00,'card','2023-12-03 06:30:00','2026-12-10 15:53:44'),(21,'ORD-2023-0024','Федорова Татьяна Сергеевна','+7 (910) 234-56-78',NULL,2,'shipped',6700.00,335.00,'cash','2023-12-05 11:00:00','2026-12-10 15:53:44'),(22,'ORD-2023-0025','ООО \"Энергия\"','+7 (495) 345-67-89','energy@mail.ru',1,'processing',180000.00,36000.00,'bank_transfer','2023-12-07 07:15:00','2026-12-10 15:53:44'),(23,'ORD-2023-0026','Морозов Андрей Игоревич','+7 (903) 456-78-90','morozov@mail.ru',2,'new',3400.00,0.00,'card','2023-12-09 13:30:00','2026-12-10 15:53:44'),(24,'ORD-2023-0027','ООО \"ЖилКомСервис\"','+7 (812) 567-89-01','jks@mail.ru',4,'delivered',42000.00,8400.00,'bank_transfer','2023-12-11 06:45:00','2026-12-10 15:53:44'),(25,'ORD-2023-0028','Лебедев Кирилл Дмитриевич','+7 (911) 678-90-12',NULL,2,'shipped',2800.00,0.00,'online','2023-12-13 09:20:00','2026-12-10 15:53:44'),(26,'ORD-2023-0029','ООО \"АгроТрейд\"','+7 (495) 789-01-23','agro@mail.ru',1,'delivered',85000.00,17000.00,'bank_transfer','2023-12-15 08:00:00','2026-12-10 15:53:44'),(27,'ORD-2023-0030','Семенова Елена Александровна','+7 (926) 890-12-34','semenova@yandex.ru',2,'new',11000.00,550.00,'card','2023-12-17 11:45:00','2026-12-10 15:53:44'),(28,'ORD-2023-0031','ООО \"ПромОборудование\"','+7 (812) 901-23-45','prom@mail.ru',4,'processing',550000.00,110000.00,'bank_transfer','2023-12-19 07:30:00','2026-12-10 15:53:44'),(29,'ORD-2023-0032','Воробьева Анна Игоревна','+7 (910) 012-34-56',NULL,2,'cancelled',4500.00,0.00,'cash','2023-12-21 12:10:00','2026-12-10 15:53:44'),(30,'ORD-2023-0033','ООО \"РемонтДом\"','+7 (495) 123-45-67','remont@mail.ru',1,'delivered',33000.00,6600.00,'card','2023-12-23 06:15:00','2026-12-10 15:53:44'),(31,'ORD-2023-0034','Ковалев Дмитрий Сергеевич','+7 (903) 234-56-78','kovalev@mail.ru',2,'shipped',8900.00,445.00,'online','2023-12-25 11:00:00','2026-12-10 15:53:44'),(32,'ORD-2023-0035','ООО \"ЭлектроСервис\"','+7 (812) 345-67-89','elservis@mail.ru',4,'new',27000.00,1350.00,'bank_transfer','2023-12-27 08:30:00','2026-12-10 15:53:44'),(33,'ORD-2023-0036','Григорьева Ольга Петровна','+7 (911) 456-78-90',NULL,2,'delivered',1600.00,0.00,'card','2023-12-29 07:45:00','2026-12-10 15:53:44'),(34,'ORD-2023-0037','ООО \"СветоТехника\"','+7 (495) 567-89-01','svet@mail.ru',1,'delivered',95000.00,19000.00,'bank_transfer','2024-01-05 06:00:00','2026-12-10 15:53:44'),(35,'ORD-2023-0038','Соловьев Максим Андреевич','+7 (926) 678-90-12','soloviev@mail.ru',2,'processing',7200.00,360.00,'card','2024-01-08 12:20:00','2026-12-10 15:53:44'),(36,'ORD-2023-0039','ООО \"ТоргСнаб\"','+7 (812) 789-01-23','torgsnab@mail.ru',4,'shipped',68000.00,13600.00,'bank_transfer','2024-01-10 09:15:00','2026-12-10 15:53:44'),(37,'ORD-2023-0040','Зайцева Наталья Игоревна','+7 (910) 890-12-34',NULL,2,'new',4300.00,0.00,'cash','2024-01-12 07:30:00','2026-12-10 15:53:44'),(38,'ORD-2023-0041','ООО \"СтройБаза\"','+7 (495) 901-23-45','stroybaza@mail.ru',1,'delivered',145000.00,29000.00,'bank_transfer','2024-01-15 11:00:00','2026-12-10 15:53:44'),(39,'ORD-2023-0042','Смирнов Павел Олегович','+7 (903) 012-34-56','smirnov.p@mail.ru',2,'cancelled',15000.00,0.00,'card','2024-01-18 13:45:00','2026-12-10 15:53:44'),(40,'ORD-2023-0043','ООО \"ЭнергоСила\"','+7 (812) 123-45-67','energo@mail.ru',4,'delivered',78000.00,15600.00,'bank_transfer','2024-01-20 08:10:00','2026-12-10 15:53:44'),(41,'ORD-2023-0044','Иванова Светлана Викторовна','+7 (911) 234-56-78',NULL,2,'shipped',5400.00,270.00,'online','2024-01-22 06:30:00','2026-12-10 15:53:44'),(42,'ORD-2023-0045','ООО \"КомплектСервис\"','+7 (495) 345-67-89','komplekt@mail.ru',1,'processing',29000.00,1450.00,'card','2024-01-25 12:15:00','2026-12-10 15:53:44'),(43,'ORD-2023-0046','Николаев Артем Сергеевич','+7 (926) 456-78-90','nikolaev@mail.ru',2,'new',3200.00,0.00,'cash','2024-01-28 09:40:00','2026-12-10 15:53:44'),(44,'ORD-2023-0047','ООО \"СветоЛюкс\"','+7 (812) 567-89-01','lux@mail.ru',4,'delivered',110000.00,22000.00,'bank_transfer','2024-02-01 07:00:00','2026-12-10 15:53:44'),(45,'ORD-2023-0048','Орлова Мария Дмитриевна','+7 (910) 678-90-12',NULL,2,'shipped',100325.00,20065.00,'card','2024-02-03 11:20:00','2026-12-11 05:47:53'),(46,'ORD-2023-0049','ООО \"ПромЭнерго\"','+7 (495) 789-01-23','promenergo@mail.ru',1,'delivered',230000.00,46000.00,'bank_transfer','2024-02-05 08:30:00','2026-12-10 15:53:44'),(47,'ORD-2023-0050','Андреев Дмитрий Игоревич','+7 (903) 890-12-34','andreev@mail.ru',2,'processing',4500.00,225.00,'online','2024-02-08 13:00:00','2026-12-10 15:53:44'),(48,'ORD-2023-0051','ООО \"ТехноСнаб\"','+7 (812) 901-23-45','tehnosnab@mail.ru',4,'new',63000.00,3150.00,'bank_transfer','2024-02-10 06:15:00','2026-12-10 15:53:44'),(49,'ORD-2023-0052','Белова Екатерина Сергеевна','+7 (911) 012-34-56',NULL,2,'cancelled',2100.00,0.00,'cash','2024-02-12 10:30:00','2026-12-10 15:53:44'),(50,'ORD-2023-0053','ООО \"СтройИнвест\"','+7 (495) 123-45-67','invest@mail.ru',1,'delivered',175000.00,35000.00,'bank_transfer','2024-02-15 07:00:00','2026-12-10 15:53:44');
/*!40000 ALTER TABLE `orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `products`
--

DROP TABLE IF EXISTS `products`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `products` (
  `id` int NOT NULL AUTO_INCREMENT,
  `sku` varchar(50) NOT NULL,
  `name` varchar(200) NOT NULL,
  `category_id` int DEFAULT NULL,
  `brand` varchar(100) DEFAULT NULL,
  `description` text,
  `purchase_price` decimal(10,2) NOT NULL,
  `retail_price` decimal(10,2) NOT NULL,
  `warranty_months` int DEFAULT '12',
  `voltage` varchar(20) DEFAULT NULL,
  `power_watt` int DEFAULT NULL,
  `is_certified` tinyint(1) DEFAULT '0',
  `created_by` int DEFAULT NULL,
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `image_path` mediumblob,
  PRIMARY KEY (`id`),
  UNIQUE KEY `sku` (`sku`),
  KEY `category_id` (`category_id`),
  KEY `created_by` (`created_by`),
  CONSTRAINT `products_ibfk_1` FOREIGN KEY (`category_id`) REFERENCES `categories` (`id`) ON DELETE SET NULL,
  CONSTRAINT `products_ibfk_2` FOREIGN KEY (`created_by`) REFERENCES `users` (`id`) ON DELETE SET NULL
) ENGINE=InnoDB AUTO_INCREMENT=52 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `products`
--

LOCK TABLES `products` WRITE;
/*!40000 ALTER TABLE `products` DISABLE KEYS */;
INSERT INTO `products` VALUES (1,'GEN-3KW-02','Генератор бензиновый 3 кВт',4,'Champion','Бензиновый генератор, 4-тактный двигатель, ручной стартер',18000.00,25000.00,12,'220V',3000,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(2,'GEN-7KW-03','Генератор бензиновый 7 кВт',4,'DDE','Мощный генератор для дома и дачи, электростартер',35000.00,48000.00,24,'220V',7000,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(3,'GEN-10KW-04','Генератор дизельный 10 кВт',4,'Huter','Дизельный генератор, низкий расход топлива, АВР',75000.00,98000.00,24,'380V',10000,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(4,'GEN-INV-2KW','Инверторный генератор 2 кВт',4,'Patriot','Компактный и тихий инверторный генератор для точной техники',22000.00,31000.00,12,'220V',2000,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(5,'GEN-5KW-05','Генератор бензиновый 5 кВт',4,'Зубр','Надежный генератор с двигателем Zongshen',24000.00,33000.00,12,'220V',5000,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(6,'STB-5KW-02','Стабилизатор напряжения 5 кВт',5,'Ресанта','Настенный стабилизатор для дома',8000.00,12000.00,12,'220V',5000,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(7,'STB-10KW-03','Стабилизатор напряжения 10 кВт',5,'Штиль','Прецизионный стабилизатор с двойным преобразованием',28000.00,39000.00,24,'220V',10000,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(8,'STB-3KW-04','Стабилизатор напряжения 3 кВт',5,'Энергия','Релейный стабилизатор, напольное исполнение',5000.00,7500.00,12,'220V',3000,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(9,'STB-15KW-05','Стабилизатор напряжения 15 кВт',5,'Ресанта','Трехфазный стабилизатор для промышленного использования',45000.00,60000.00,24,'380V',15000,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(10,'STB-1KW-06','Стабилизатор напряжения 1 кВт',5,'Ресанта','Компактный стабилизатор для бытовой техники',2500.00,3800.00,12,'220V',1000,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(11,'CBL-VVG-2X15','Кабель ВВГнг 2х1.5',6,'Кабель-М','Медный кабель, 2 жилы, сечение 1.5 мм2',30.00,65.00,0,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(12,'CBL-VVG-2X25','Кабель ВВГнг 2х2.5',6,'Кабель-М','Медный кабель, 2 жилы, сечение 2.5 мм2',45.00,90.00,0,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(13,'CBL-VVG-3X15','Кабель ВВГнг 3х1.5',6,'Кабель-М','Медный кабель, 3 жилы, сечение 1.5 мм2',40.00,80.00,0,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(14,'CBL-VVG-3X6','Кабель ВВГнг 3х6',6,'Кабель-М','Медный кабель, 3 жилы, сечение 6 мм2',120.00,240.00,0,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(15,'CBL-VVG-4X25','Кабель ВВГнг 4х2.5',6,'Спецкабель','Медный кабель, 4 жилы, сечение 2.5 мм2',75.00,145.00,0,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(16,'CBL-AVG-3X4','Кабель АВВГ 3х4',6,'Камкабель','Алюминиевый кабель, 3 жилы, сечение 4 мм2',60.00,110.00,0,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(17,'CBL-KG-3X25','Кабель КГ 3х2.5',6,'Кабель-М','Гибкий медный кабель для переносок',85.00,160.00,0,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(18,'CBL-VVG-5X10','Кабель ВВГнг 5х10',6,'Спецкабель','Медный кабель, 5 жил, сечение 10 мм2 (для 380В)',350.00,650.00,0,'380V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(19,'CBL-SIP-4X16','Кабель СИП 4х16',6,'Камкабель','Самонесущий изолированный провод для воздушных линий',150.00,280.00,0,'380V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(20,'CBL-VVG-3X10','Кабель ВВГнг 3х10',6,'Кабель-М','Медный кабель, 3 жилы, сечение 10 мм2',200.00,380.00,0,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(21,'CBL-VVG-2X4','Кабель ВВГнг 2х4',6,'Кабель-М','Медный кабель, 2 жилы, сечение 4 мм2',70.00,135.00,0,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(22,'CBL-VVG-3X1','Кабель ВВГнг 3х1.0',6,'Кабель-М','Медный кабель, 3 жилы, сечение 1.0 мм2',25.00,55.00,0,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(23,'CBL-PVS-2X075','Провод ПВС 2х0.75',6,'Кабель-М','Провод соединительный для бытовой техники',15.00,35.00,0,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(24,'CBL-SIP-2X16','Кабель СИП 2х16',6,'Камкабель','Самонесущий провод для ввода в дом',80.00,150.00,0,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(25,'CBL-VVG-4X6','Кабель ВВГнг 4х6',6,'Спецкабель','Медный кабель, 4 жилы, сечение 6 мм2',220.00,410.00,0,'380V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(26,'LED-E27-5W','Лампа светодиодная E27 5Вт',7,'Philips','Груша, теплый свет 3000К',50.00,110.00,24,'220V',5,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(27,'LED-E27-7W','Лампа светодиодная E27 7Вт',7,'Osram','Груша, нейтральный свет 4000К',60.00,130.00,24,'220V',7,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(28,'LED-E27-12W','Лампа светодиодная E27 12Вт',7,'Philips','Груша, холодный свет 6500К',90.00,180.00,24,'220V',12,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(29,'LED-E14-5W','Лампа светодиодная E14 5Вт',7,'Camelion','Свеча на ветру, теплый свет',45.00,100.00,24,'220V',5,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(30,'LED-E14-7W','Лампа светодиодная E14 7Вт',7,'Osram','Шар, нейтральный свет',65.00,140.00,24,'220V',7,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(31,'LED-GU10-5W','Лампа светодиодная GU10 5Вт',7,'Naval','Поворотная, для точечных светильников',55.00,115.00,24,'220V',5,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(32,'LED-GU53-7W','Лампа светодиодная GU5.3 7Вт',7,'Gauss','Для натяжных потолков, 12В',70.00,150.00,24,'12V',7,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(33,'LED-E27-20W','Лампа светодиодная E27 20Вт',7,'Ecola','Мощная лампа для улицы или гаража',150.00,290.00,24,'220V',20,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(34,'LED-E27-10W','Лампа светодиодная E27 10Вт',7,'Philips','Стандартная лампа, 6500К',80.00,150.00,24,'220V',10,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(35,'LED-E27-15W','Лампа светодиодная E27 15Вт',7,'Feron','Яркая лампа, 4000К',110.00,210.00,24,'220V',15,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(36,'LED-T8-10W','Лампа линейная T8 10Вт',7,'Camelion','Длина 60 см, для офисных светильников',180.00,340.00,24,'220V',10,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(37,'LED-T8-20W','Лампа линейная T8 20Вт',7,'Camelion','Длина 120 см, для офисных светильников',250.00,480.00,24,'220V',20,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(38,'LED-E27-3W','Лампа светодиодная E27 3Вт',7,'Gauss','Маломощная лампа для дежурного света',35.00,80.00,24,'220V',3,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(39,'LED-GX53-10W','Лампа светодиодная GX53 10Вт',7,'Naval','Для потолочных светильников',120.00,240.00,24,'220V',10,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(40,'LED-E14-4W','Лампа светодиодная E14 4Вт',7,'ЭРА','Маленькая лампа для бра',40.00,85.00,24,'220V',4,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(42,'BRK-IEK-25A','Автоматический выключатель 1P 25A',1,'IEK','Модульный автомат, характеристика C',130.00,270.00,24,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(43,'BRK-EKF-32A','Автоматический выключатель 1P 32A',1,'EKF','Модульный автомат, характеристика C',140.00,290.00,24,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(45,'BRK-SCH-40A','Автоматический выключатель 2P 40A',1,'Schneider','Двухполюсный автомат',450.00,850.00,36,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(46,'BRK-DIF-32A','Дифавтомат 1P+N 32A',1,'IEK','Защита от утечки тока 30мА',1200.00,2200.00,24,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(47,'BRK-UZO-40A','УЗО 2P 40A 30мА',1,'EKF','Устройство защитного отключения',900.00,1600.00,24,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(48,'SCK-IEK-16A','Розетка с з/к 16A белая',1,'IEK','Скрытая установка, с заземлением',90.00,180.00,12,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(49,'SCK-SCH-16A','Розетка с з/к 16A белая',1,'Schneider','Серия Unica, скрытая установка',250.00,480.00,24,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL),(50,'SWT-LEG-10A','Выключатель 1-клавишный',1,'Legrand','Скрытая установка, белый',180.00,350.00,24,'220V',0,1,1,'2026-12-10 15:52:13','2026-12-10 15:52:13',NULL);
/*!40000 ALTER TABLE `products` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `roles`
--

DROP TABLE IF EXISTS `roles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `roles` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(50) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `name` (`name`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `roles`
--

LOCK TABLES `roles` WRITE;
/*!40000 ALTER TABLE `roles` DISABLE KEYS */;
INSERT INTO `roles` VALUES (1,'администратор'),(4,'продавец'),(2,'товаровед');
/*!40000 ALTER TABLE `roles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `stock`
--

DROP TABLE IF EXISTS `stock`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `stock` (
  `id` int NOT NULL AUTO_INCREMENT,
  `product_id` int NOT NULL,
  `quantity` int DEFAULT '0',
  `reserved_quantity` int DEFAULT '0',
  `min_stock_level` int DEFAULT '0',
  `location` varchar(50) DEFAULT NULL,
  `last_inventory_date` date DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `product_id` (`product_id`),
  CONSTRAINT `stock_ibfk_1` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `stock`
--

LOCK TABLES `stock` WRITE;
/*!40000 ALTER TABLE `stock` DISABLE KEYS */;
INSERT INTO `stock` VALUES (1,1,15,2,5,'Склад А, Зона 1, Стеллаж 3','2023-10-01','2026-12-08 22:13:53'),(2,2,8,0,3,'Склад А, Зона 1, Стеллаж 4','2023-10-01','2026-12-08 22:13:53'),(3,3,5000,500,1000,'Склад А, Зона 2, Бухта 12','2023-10-01','2026-12-08 22:13:53'),(4,4,1200,50,200,'Склад Б, Зона 1, Коробка 45','2023-10-02','2026-12-08 22:13:53'),(5,5,800,0,150,'Склад Б, Зона 1, Коробка 46','2023-10-02','2026-12-08 22:13:53'),(6,6,3000,0,500,'Склад А, Зона 2, Бухта 13','2023-10-01','2026-12-08 22:13:53');
/*!40000 ALTER TABLE `stock` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `suppliers`
--

DROP TABLE IF EXISTS `suppliers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `suppliers` (
  `id` int NOT NULL AUTO_INCREMENT,
  `company_name` varchar(150) NOT NULL,
  `contact_person` varchar(100) DEFAULT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `email` varchar(100) DEFAULT NULL,
  `address` text,
  `inn` varchar(12) DEFAULT NULL,
  `kpp` varchar(9) DEFAULT NULL,
  `payment_terms` text,
  `delivery_terms` text,
  `is_active` tinyint(1) DEFAULT '1',
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `suppliers`
--

LOCK TABLES `suppliers` WRITE;
/*!40000 ALTER TABLE `suppliers` DISABLE KEYS */;
INSERT INTO `suppliers` VALUES (1,'ООО \"ЭлектроСнаб\"','Алексей Смирнов','+7 (495) 111-22-33','sales@electrosnab.ru','г. Москва, ул. Ленина, д. 10, оф. 5','7701234567','770101001','Оплата по счету, 100% предоплата','Самовывоз или доставка ТК',1,'2026-12-08 22:13:53','2026-12-08 22:13:53'),(2,'АО \"ЭнергоТрейд\"','Дмитрий Волков','+7 (812) 444-55-66','info@energotrade.ru','г. Санкт-Петербург, пр. Невский, д. 25','7809876543','780901001','Отсрочка платежа 14 дней','Доставка до склада покупателя',1,'2026-12-08 22:13:53','2026-12-08 22:13:53'),(3,'ИП Кузнецов В.А.','Виктор Кузнецов','+7 (903) 777-88-99','kuznetsov@mail.ru','г. Екатеринбург, ул. Мира, д. 5','660112233445','','Наличный расчет','Самовывоз',1,'2026-12-08 22:13:53','2026-12-08 22:13:53');
/*!40000 ALTER TABLE `suppliers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `supplies`
--

DROP TABLE IF EXISTS `supplies`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `supplies` (
  `id` int NOT NULL AUTO_INCREMENT,
  `supply_number` varchar(50) NOT NULL,
  `supplier_id` int NOT NULL,
  `merchandiser_id` int DEFAULT NULL,
  `total_cost` decimal(12,2) DEFAULT '0.00',
  `status` enum('ordered','in_transit','received','cancelled') DEFAULT 'ordered',
  `invoice_file` varchar(255) DEFAULT NULL,
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `received_at` timestamp NULL DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `supply_number` (`supply_number`),
  KEY `supplier_id` (`supplier_id`),
  KEY `merchandiser_id` (`merchandiser_id`),
  CONSTRAINT `supplies_ibfk_1` FOREIGN KEY (`supplier_id`) REFERENCES `suppliers` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `supplies_ibfk_2` FOREIGN KEY (`merchandiser_id`) REFERENCES `users` (`id`) ON DELETE SET NULL
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `supplies`
--

LOCK TABLES `supplies` WRITE;
/*!40000 ALTER TABLE `supplies` DISABLE KEYS */;
INSERT INTO `supplies` VALUES (1,'SUP-2023-001',1,3,250000.00,'received','invoice_001.pdf','2023-09-15 08:00:00','2023-09-20 13:00:00'),(2,'SUP-2023-002',2,3,150000.00,'in_transit','invoice_002.pdf','2023-10-01 07:00:00',NULL),(3,'SUP-2023-003',3,3,85000.00,'ordered',NULL,'2023-10-08 12:30:00',NULL);
/*!40000 ALTER TABLE `supplies` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `supply_items`
--

DROP TABLE IF EXISTS `supply_items`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `supply_items` (
  `id` int NOT NULL AUTO_INCREMENT,
  `supply_id` int NOT NULL,
  `product_id` int NOT NULL,
  `quantity` int NOT NULL,
  `unit_cost` decimal(10,2) NOT NULL,
  `total_cost` decimal(10,2) NOT NULL,
  `quality_status` enum('pending','passed','failed') DEFAULT 'pending',
  PRIMARY KEY (`id`),
  KEY `supply_id` (`supply_id`),
  KEY `product_id` (`product_id`),
  CONSTRAINT `supply_items_ibfk_1` FOREIGN KEY (`supply_id`) REFERENCES `supplies` (`id`) ON DELETE CASCADE,
  CONSTRAINT `supply_items_ibfk_2` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `supply_items`
--

LOCK TABLES `supply_items` WRITE;
/*!40000 ALTER TABLE `supply_items` DISABLE KEYS */;
INSERT INTO `supply_items` VALUES (1,1,1,10,25000.00,250000.00,'passed'),(2,2,2,10,15000.00,150000.00,'pending'),(3,3,3,1000,50.00,50000.00,'pending'),(4,3,4,500,80.00,40000.00,'pending');
/*!40000 ALTER TABLE `supply_items` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `id` int NOT NULL AUTO_INCREMENT,
  `login` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `full_name` varchar(150) NOT NULL,
  `email` varchar(100) NOT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `role_id` int NOT NULL,
  `hire_date` date DEFAULT NULL,
  `is_active` tinyint(1) DEFAULT '1',
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `login` (`login`),
  UNIQUE KEY `email` (`email`),
  KEY `role_id` (`role_id`),
  CONSTRAINT `users_ibfk_1` FOREIGN KEY (`role_id`) REFERENCES `roles` (`id`) ON DELETE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=57 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'i.ivanov','6a55d9aa3f0b1e044f43302fda96a2c4a6c90134b2d2e035aac9b29ef0d92dc9','Иванов Иван Иванович','i.ivanov@electro.ru','+7 (999) 123-45-67',1,'2020-01-15',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(2,'s.petrov','7f2253cc6276403cebba131795374afbced34b2b6711b329b4664a28a2fe11eb','Петров Сергей Николаевич','s.petrov@electro.ru','+7 (999) 234-56-78',4,'2021-03-10',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(3,'m.sidorova','4f1f6b796e72514d51c50c5322bab8455b98623bf10f8123bc3910253b17a5c2','Сидорова Мария Алексеевна','m.sidorova@electro.ru','+7 (999) 345-67-89',2,'2022-06-01',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(4,'a.smirnov','78f0f9e0095770f54786d0ddc201976c5259c90b13c7f2ebc4369c653525b093','Смирнов Алексей Дмитриевич','a.smirnov@electro.ru','+7 (999) 456-78-90',4,'2019-11-20',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(5,'d.kuznetsov','a35233b6945b776c2d492c23eb85020cded40758a6e0e5d301ade0f8b6598d77','Кузнецов Дмитрий Александрович','d.kuznetsov@electro.ru','+7 (999) 000-00-05',1,'2021-05-15',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(6,'e.popova','bf9b2a48c91dfe31379b8f2ca36036f020a3f0dedeb5763c722f562861da75bb','Попова Елена Владимировна','e.popova@electro.ru','+7 (999) 000-00-06',1,'2022-01-20',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(7,'s.vasiliev','8c6dcec4e6905518e353a5a8cee7ef0267a4fba55526e795c76cf0f017d7c625','Васильев Сергей Петрович','s.vasiliev@electro.ru','+7 (999) 000-00-07',2,'2021-06-10',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(8,'m.sokolov','c4d15106528ea7745f6be2a6bad77f96ade405cd23a117f94146423c9dfa4f91','Соколов Михаил Андреевич','m.sokolov@electro.ru','+7 (999) 000-00-08',2,'2021-07-22',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(9,'a.mikhailov','614563c9c76b0c58d878331e6d70bdf6278e08abbcdb51b874be1a927f9ff5d8','Михайлов Артем Игоревич','a.mikhailov@electro.ru','+7 (999) 000-00-09',2,'2022-02-14',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(10,'i.novikov','6b1753dd0b5a9c89b51e7846c07d5f08767dda50c7684a5f5cc5bc8ef3864202','Новиков Илья Дмитриевич','i.novikov@electro.ru','+7 (999) 000-00-10',2,'2022-03-30',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(11,'k.fedorov','56d52326ab15430788b02ccfd445185ff75c9a12b28a6b0a49b5990cf9360e8e','Федоров Кирилл Алексеевич','k.fedorov@electro.ru','+7 (999) 000-00-11',2,'2022-08-05',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(12,'n.morozov','cb125cacf708736b177e14592631f9a1e873e794632eabf747a5266198e3eb48','Морозов Никита Сергеевич','n.morozov@electro.ru','+7 (999) 000-00-12',2,'2023-01-15',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(13,'m.volkov','29aac9e44147dddfca601efcba3c07b565c30555d07ff32ccc5fb8ba9714d702','Волков Матвей Андреевич','m.volkov@electro.ru','+7 (999) 000-00-13',2,'2023-04-20',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(14,'r.alekseev','1266af15555f0e4ef1f25dd81a11f9fa31b543d62382fa2445a4d471458296ce','Алексеев Роман Павлович','r.alekseev@electro.ru','+7 (999) 000-00-14',2,'2023-09-01',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(15,'ekaterina.l','e241e33721ace9e4bde5dcdcf362052a3dfe8e73c28807593f52058277290623','Лебедева Екатерина Викторовна','ekaterina.l@mail.ru','+7 (999) 111-11-15',4,'2023-01-10',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(16,'anna_sem','ea74c7deffea38bdbeae12e2256e52acf74264f3f72776b6778dbe5f4e1f890b','Семенова Анна Павловна','anna.sem@mail.ru','+7 (999) 111-11-16',1,'2023-01-12',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(17,'daria.egorova','50d2299a38a2ac06ee06b813cc1ad87c5dcb08a5079f6c29fabd52ec4ed5c0b7','Егорова Дарья Максимовна','d.egorova@mail.ru','+7 (999) 111-11-17',2,'2023-01-15',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(18,'alina_pavlova','64f3d7e6c2034dab1d3101875d8486325f91d9ac1357c0e044dcf0394593932e','Павлова Алина Олеговна','alina.p@mail.ru','+7 (999) 111-11-18',4,'2023-01-20',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(19,'ksenia.k','2bf19e4b71408e668b3e3e5a278d6a0c43816875d71f873f504583152f2cdbdc','Козлова Ксения Игоревна','ksenia.k@mail.ru','+7 (999) 111-11-19',2,'2023-02-01',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(20,'nastya_step','294f856c4dac72263aaf1cda473708a6750fbd90ef7ad0801f8d0a4e3122097a','Степанова Анастасия Андреевна','a.stepanova@mail.ru','+7 (999) 111-11-20',4,'2023-02-05',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(21,'vika.nikol','81d11db25fa1efb46471ece14958eec4c40bb0492ac04c3399054e1ea9f3b144','Николаева Виктория Сергеевна','vika.n@mail.ru','+7 (999) 111-11-21',1,'2023-02-10',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(22,'polina_orlova','38de63090c08e1d2d6dcdd250b2bf335ead9f43e6e58feb356e90b4b32b1d0ee','Орлова Полина Дмитриевна','p.orlova@mail.ru','+7 (999) 111-11-22',4,'2023-02-15',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(23,'sofia.andreeva','06279bc6f14e82459099d5e6f5c52bc8aa81f05f675f4467907817369dcdb90b','Андреева София Алексеевна','sofia.a@mail.ru','+7 (999) 111-11-23',4,'2023-02-20',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(24,'lera.makarova','6ac4943e3c101d2568c0338b65db28223ef1982f5af83ef456f16ced3c5dfdfe','Макарова Валерия Петровна','lera.m@mail.ru','+7 (999) 111-11-24',4,'2023-03-01',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(25,'tanya.nikitina','8dc41080ed435727e76d40e2c176304d86bb66a4a30541aa73d09d8a9aa29a8d','Никитина Татьяна Владимировна','t.nikitina@mail.ru','+7 (999) 111-11-25',2,'2023-03-05',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(26,'olga.zakh','e05744c4a34be4e473d9ab5fee2ceffdb3782465fe3306b109cce89afc31372f','Захарова Ольга Николаевна','o.zakharova@mail.ru','+7 (999) 111-11-26',2,'2023-03-10',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(27,'natalia.z','a90e7615e1d98f78a13ce8278fdcd8d9780fc0d9a371393568c8e6db89873468','Зайцева Наталья Степановна','n.zaitseva@mail.ru','+7 (999) 111-11-27',1,'2023-03-15',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(28,'julia.sol','a780ae97ff89b6d73e6c513610ffac9ddfa50739d96fae01d055ebdb1c331611','Соловьева Юлия Андреевна','j.solovieva@mail.ru','+7 (999) 111-11-28',1,'2023-03-20',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(29,'sveta.b','ffe755f3c8d6aee0fd9801d6821755b92e2d86a2aafd878afe7615c7b84fb601','Борисова Светлана Валентиновна','s.borisova@mail.ru','+7 (999) 111-11-29',1,'2023-04-01',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(30,'margo.yakovleva','7cca91aca911774ad332af5504ec056fef4a10a4b84c2248678bfa38c5ac9d0d','Яковлева Маргарита Егоровна','m.yakovleva@mail.ru','+7 (999) 111-11-30',1,'2023-04-05',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(31,'luda.grig','eb84005a104760f14a64a24bc320746d3e066761c64827e0df0f618d5fdfc05a','Григорьева Людмила Дмитриевна','l.grigorieva@mail.ru','+7 (999) 111-11-31',2,'2023-04-10',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(32,'irina.romanova','c5e8a63d318d18e81ae1da18f77f1398c921c4325d177d4876b12c1b695821c3','Романова Ирина Сергеевна','i.romanova@mail.ru','+7 (999) 111-11-32',2,'2023-04-15',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(33,'elena.vorobieva','25c9cbea60f3b879710e890de99b56a0f8242995adb2693f1da6450b6928cb5a','Воробьева Елена Игоревна','e.vorobieva@mail.ru','+7 (999) 111-11-33',4,'2023-04-20',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(34,'oksana.sergeeva','b44aaae160577d4de5544b3b3a8b14b61ed419a904ab77ab976fb28147a48f17','Сергеева Оксана Павловна','o.sergeeva@mail.ru','+7 (999) 111-11-34',4,'2023-05-01',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(35,'nadezhda.k','e909f9e515602865e9ecf7d80b6eda2a7ef9aeb4f37baaeed54ae9947dc4cfe3','Кузьмина Надежда Олеговна','n.kuzmina@mail.ru','+7 (999) 111-11-35',4,'2023-05-05',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(36,'veronika.frolova','274a2988a1bbfa9e85029b192e33b16a4353b4877d7bf5c79184d63c3036182b','Фролова Вероника Максимовна','v.frolova@mail.ru','+7 (999) 111-11-36',4,'2023-05-10',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(37,'larisa.aa','c3a57f10300705f31bb4741cf400280acd2efcc2ed1ee5f29288fc982e052d77','Александрова Лариса Викторовна','l.alexandrova@mail.ru','+7 (999) 111-11-',2,'2023-05-15',1,'2026-12-08 22:13:53','2026-12-11 05:43:14'),(38,'galina.d','4682ec517998ba52227ec9f42e12bcb1269e1ca9a0ca6d6f81c6bca6ece0047c','Дмитриева Галина Андреевна','g.dmitrieva@mail.ru','+7 (999) 111-11-38',2,'2023-05-20',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(39,'tamara.koroleva','ecaf33fb95b63dfb99d1ee141edad3c051a6697dba30528433e2a4a0cc9dc35d','Королева Тамара Артемовна','t.koroleva@mail.ru','+7 (999) 111-11-39',1,'2023-06-01',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(40,'lidia.guseva','37d6ebee22cc88d25753f0055718d84ad034fa59c7d39e3985eebbe4cb8dc48e','Гусева Лидия Денисовна','l.guseva@mail.ru','+7 (999) 111-11-40',2,'2023-06-05',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(41,'raisa.kiseleva','d426dced56852551cef547c0d577d298dd0c0f727fef7d27aa4092127247985d','Киселева Раиса Романовна','r.kiseleva@mail.ru','+7 (999) 111-11-41',2,'2023-06-10',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(42,'nina.ilina','039e9fe9a544feca78e14dd55fa65a12a59af950534be80ba8b47ed2880b0301','Ильина Нина Александровна','n.ilyina@mail.ru','+7 (999) 111-11-42',4,'2023-06-15',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(43,'zoya.maksimova','f7bf4d438c4c304d148fc50035fec14bdac57517debcf324aa159e8b51bea8fc','Максимова Зоя Егоровна','z.maksimova@mail.ru','+7 (999) 111-11-43',1,'2023-06-20',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(44,'vera.polyakova','d1cb7d762facafaeacae1620102fd3fabd815b8b71ba87e0bd94e5ea404b0bac','Полякова Вера Валерьевна','v.polyakova@mail.ru','+7 (999) 111-11-44',2,'2023-07-01',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(45,'klavdia.s','0839ee0bbfce2d1e637a0e853c698e1ba24626ae92eae77f780e737b57b8cc02','Сорокина Клавдия Ильинична','k.sorokina@mail.ru','+7 (999) 111-11-45',4,'2023-07-05',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(46,'tamara.vinogradova','191015e9741e07a9d89ad83baa631133285fe248f4a182b8d54e65c0e2e53bd9','Виноградова Тамара Антоновна','t.vinogradova@mail.ru','+7 (999) 111-11-46',4,'2023-07-10',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(47,'valentina.k','6b0e371b3beff1c7bf84003d1757302667f3e486223682e513951bedb76d2a31','Ковалева Валентина Михайловна','v.kovaleva@mail.ru','+7 (999) 111-11-47',1,'2023-07-15',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(48,'ekaterina.belova','fe51d6abe90851778ac1e26266fe2477cae045508f73ca95f29b0b6125bf4c91','Белова Екатерина Тимофеевна','e.belova@mail.ru','+7 (999) 111-11-48',2,'2023-07-20',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(49,'anna.medvedeva','e79b305d69bf4e8f301e745588324654d30dda6b92c30196f62e5410d5b649b5','Медведева Анна Артуровна','a.medvedeva@mail.ru','+7 (999) 111-11-49',2,'2023-08-01',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(51,'daria.t','0e57b359dce61de07b026a6d35fd9679cea931cb1ae2b718fba1784de0c769f0','Тарасова Дарья Дмитриевна','d.tarasova@mail.ru','+7 (999) 111-11-51',4,'2023-08-10',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(52,'alina.zhukova','38e3c9679a6807dc48cbd7649d20507a9080c1f15623d53d130287d9aa265a5d','Жукова Алина Александровна','a.zhukova@mail.ru','+7 (999) 111-11-52',4,'2023-08-15',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(53,'ksenia.krylova','156908ae04823ac00ab48253e8803f6378b518da492580ba3e9af1465f748b6b','Крылова Ксения Сергеевна','k.krylova@mail.ru','+7 (999) 111-11-53',4,'2023-08-20',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(54,'sofia.tihonova','4ca7b125819e6b70f771b7cb9634fc84b66674762d676bcf6500251970cc6dc8','Тихонова София Максимовна','s.tihonova@mail.ru','+7 (999) 111-11-54',4,'2023-09-01',1,'2026-12-08 22:13:53','2026-12-08 22:15:58'),(55,' dsfdsfsdfds','dfsdfsdfdsfdf','Вава Ывавыа','fsdfdsfdfd','+7 (456) 465-46-54',1,NULL,1,'2026-12-11 00:34:05','2026-12-11 00:34:05'),(56,'sdfdsfsdfsdfsd','592b0a41a8462d14b5de7314d304b2f5a9b2b4b6ae54d53d98f774c526653487','Выаываы Выавы Ыв Ывааыв ','sdfsdfdsfsd','+7 (546) 545-64-',4,'2026-12-02',1,'2026-12-11 05:43:02','2026-12-11 05:43:02');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-12 22:59:49

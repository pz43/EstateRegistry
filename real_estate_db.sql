-- phpMyAdmin SQL Dump
-- version 5.2.0
-- https://www.phpmyadmin.net/
--
-- Хост: 127.0.0.1:3306
-- Время создания: Дек 07 2026 г., 10:10
-- Версия сервера: 8.0.30
-- Версия PHP: 8.1.9

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- База данных: `real_estate_db`
--

-- --------------------------------------------------------

--
-- Структура таблицы `apartments`
--

CREATE TABLE `apartments` (
  `id` int NOT NULL,
  `owner_id` int DEFAULT NULL COMMENT 'Ссылка на владельца (продавца) из таблицы клиентов',
  `area` decimal(5,2) NOT NULL COMMENT 'Метраж квартиры (например, 54.50)',
  `rooms_count` int NOT NULL COMMENT 'Количество комнат',
  `floor` int NOT NULL COMMENT 'Этаж, на котором находится квартира',
  `total_floors` int NOT NULL COMMENT 'Всего этажей в доме (для валидации)',
  `address` varchar(255) COLLATE utf8mb4_general_ci NOT NULL COMMENT 'Полный адрес объекта',
  `price` decimal(12,2) NOT NULL COMMENT 'Стоимость квартиры',
  `status` enum('available','reserved','sold') COLLATE utf8mb4_general_ci NOT NULL DEFAULT 'available' COMMENT 'Статус: Свободна, Забронирована, Продана'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Дамп данных таблицы `apartments`
--

INSERT INTO `apartments` (`id`, `owner_id`, `area`, `rooms_count`, `floor`, `total_floors`, `address`, `price`, `status`) VALUES
(1, 1, '35.20', 1, 3, 9, 'ул. Ленина, д. 10, кв. 15', '3200000.00', 'available'),
(2, 1, '54.50', 2, 5, 12, 'ул. Пушкина, д. 4, кв. 78', '5100000.00', 'available'),
(3, 2, '78.10', 3, 2, 5, 'пр. Просвещения, д. 25, кв. 3', '7500000.00', 'available');

-- --------------------------------------------------------

--
-- Структура таблицы `clients`
--

CREATE TABLE `clients` (
  `id` int NOT NULL,
  `full_name` varchar(255) COLLATE utf8mb4_general_ci NOT NULL COMMENT 'ФИО клиента',
  `phone` varchar(20) COLLATE utf8mb4_general_ci NOT NULL COMMENT 'Номер телефона',
  `client_type` enum('buyer','seller','both','exchange') COLLATE utf8mb4_general_ci NOT NULL DEFAULT 'buyer' COMMENT 'Тип: Покупатель, Продавец, Оба, Обмен'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Дамп данных таблицы `clients`
--

INSERT INTO `clients` (`id`, `full_name`, `phone`, `client_type`) VALUES
(1, 'Иванов Иван Иванович', '+7 (999) 111-22-33', 'seller'),
(2, 'Петрова Анна Сергеевна', '+7 (999) 222-33-44', 'seller'),
(3, 'Сидоров Алексей Петрович', '+7 (999) 333-44-55', 'buyer'),
(4, 'Кузнецова Мария Владимировна', '+7 (999) 444-55-66', 'buyer');

-- --------------------------------------------------------

--
-- Структура таблицы `deal_applications`
--

CREATE TABLE `deal_applications` (
  `id` int NOT NULL,
  `client_id` int NOT NULL COMMENT 'Ссылка на клиента-покупателя',
  `deal_type` enum('purchase','sale','exchange') COLLATE utf8mb4_general_ci NOT NULL DEFAULT 'purchase' COMMENT 'Тип сделки (купля, продажа, обмен)',
  `min_area` decimal(5,2) DEFAULT NULL COMMENT 'Минимальный желаемый метраж',
  `rooms_count` int DEFAULT NULL COMMENT 'Желаемое количество комнат',
  `desired_floor` int DEFAULT NULL COMMENT 'Желаемый этаж (или NULL, если неважно)',
  `max_price` decimal(12,2) DEFAULT NULL COMMENT 'Максимальный бюджет',
  `status` enum('active','processed','waiting_list','cancelled') COLLATE utf8mb4_general_ci NOT NULL DEFAULT 'active' COMMENT 'Статус: Активна, Обработана, В листе ожидания (если нет вариантов), Отменена',
  `created_at` timestamp NULL DEFAULT CURRENT_TIMESTAMP COMMENT 'Дата создания для сортировки в листе ожидания'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Дамп данных таблицы `deal_applications`
--

INSERT INTO `deal_applications` (`id`, `client_id`, `deal_type`, `min_area`, `rooms_count`, `desired_floor`, `max_price`, `status`, `created_at`) VALUES
(1, 3, 'purchase', '50.00', 2, 5, '5500000.00', 'active', '2026-11-29 12:51:47'),
(2, 4, 'purchase', '100.00', 4, NULL, '4000000.00', 'active', '2026-11-29 12:51:47');

--
-- Индексы сохранённых таблиц
--

--
-- Индексы таблицы `apartments`
--
ALTER TABLE `apartments`
  ADD PRIMARY KEY (`id`),
  ADD KEY `fk_apartment_owner` (`owner_id`);

--
-- Индексы таблицы `clients`
--
ALTER TABLE `clients`
  ADD PRIMARY KEY (`id`);

--
-- Индексы таблицы `deal_applications`
--
ALTER TABLE `deal_applications`
  ADD PRIMARY KEY (`id`),
  ADD KEY `fk_application_client` (`client_id`);

--
-- AUTO_INCREMENT для сохранённых таблиц
--

--
-- AUTO_INCREMENT для таблицы `apartments`
--
ALTER TABLE `apartments`
  MODIFY `id` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT для таблицы `clients`
--
ALTER TABLE `clients`
  MODIFY `id` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT для таблицы `deal_applications`
--
ALTER TABLE `deal_applications`
  MODIFY `id` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- Ограничения внешнего ключа сохраненных таблиц
--

--
-- Ограничения внешнего ключа таблицы `apartments`
--
ALTER TABLE `apartments`
  ADD CONSTRAINT `fk_apartment_owner` FOREIGN KEY (`owner_id`) REFERENCES `clients` (`id`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `deal_applications`
--
ALTER TABLE `deal_applications`
  ADD CONSTRAINT `fk_application_client` FOREIGN KEY (`client_id`) REFERENCES `clients` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

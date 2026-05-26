-- ============================================================================
-- COMPLETE FUELWATCH DATABASE SETUP & DATA POPULATION
-- ============================================================================
-- This is an all-in-one script that:
-- 1. Creates the database
-- 2. Creates all tables with proper schema
-- 3. Adds users and sample data
-- ============================================================================

USE mysql;

-- ====================== STEP 1: CREATE DATABASE ======================
CREATE DATABASE IF NOT EXISTS fuelwatch;
USE fuelwatch;

-- ====================== STEP 2: CREATE USERS TABLE ======================
CREATE TABLE IF NOT EXISTS users (
    user_id INT AUTO_INCREMENT PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    role VARCHAR(20) DEFAULT 'user' COMMENT 'admin or user',
    gas_station VARCHAR(50) DEFAULT 'Station A',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_username (username),
    INDEX idx_role (role),
    INDEX idx_gas_station (gas_station)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ====================== STEP 3: CREATE FUEL_PRICES TABLE ======================
CREATE TABLE IF NOT EXISTS fuel_prices (
    fuel_prices_id INT AUTO_INCREMENT PRIMARY KEY,
    fuel_type VARCHAR(20) NOT NULL COMMENT 'Gasoline or Diesel',
    price_per_liter DECIMAL(10, 2) NOT NULL,
    date_updated TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    change_type VARCHAR(20) DEFAULT 'stable' COMMENT 'increase, decrease, or stable',
    user_id INT NOT NULL,
    gas_station VARCHAR(50) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(user_id) ON DELETE CASCADE,
    INDEX idx_fuel_type (fuel_type),
    INDEX idx_user_id (user_id),
    INDEX idx_gas_station (gas_station),
    INDEX idx_date_updated (date_updated)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ====================== STEP 4: CLEAR EXISTING DATA (if any) ======================
TRUNCATE TABLE fuel_prices;
DELETE FROM users;

-- ====================== STEP 5: INSERT ADMIN USERS ======================
INSERT INTO users (full_name, username, password, role, gas_station) 
VALUES 
('System Administrator', 'admin', 'admin123', 'admin', 'HEADQUARTERS'),
('Manager - Maria Santos', 'manager', 'manager123', 'admin', 'HEADQUARTERS');

-- ====================== STEP 6: INSERT REGULAR USERS ======================
INSERT INTO users (full_name, username, password, role, gas_station) 
VALUES 
('Juan Dela Cruz', 'ajuan', '123', 'user', 'Station A'),
('Maria Garcia', 'maria', 'pass123', 'user', 'Station B'),
('Pedro Santos', 'pedro', 'pass123', 'user', 'Station C'),
('Rosa Mendoza', 'rosa', 'pass123', 'user', 'Station D');

-- ====================== STEP 7: INSERT REALISTIC SAMPLE DATA ======================

-- -------- STATION A - JUAN (Trend: DOWN ↓) --------
INSERT INTO fuel_prices (fuel_type, price_per_liter, date_updated, change_type, user_id, gas_station) 
VALUES 
('Gasoline', 58.50, DATE_SUB(NOW(), INTERVAL 28 DAY), 'stable', 3, 'Station A'),
('Diesel', 55.00, DATE_SUB(NOW(), INTERVAL 28 DAY), 'stable', 3, 'Station A'),
('Gasoline', 59.25, DATE_SUB(NOW(), INTERVAL 21 DAY), 'increase', 3, 'Station A'),
('Diesel', 55.75, DATE_SUB(NOW(), INTERVAL 21 DAY), 'increase', 3, 'Station A'),
('Gasoline', 60.00, DATE_SUB(NOW(), INTERVAL 14 DAY), 'increase', 3, 'Station A'),
('Diesel', 56.50, DATE_SUB(NOW(), INTERVAL 14 DAY), 'increase', 3, 'Station A'),
('Gasoline', 60.00, DATE_SUB(NOW(), INTERVAL 7 DAY), 'stable', 3, 'Station A'),
('Diesel', 56.50, DATE_SUB(NOW(), INTERVAL 7 DAY), 'stable', 3, 'Station A'),
('Gasoline', 59.00, NOW(), 'decrease', 3, 'Station A'),
('Diesel', 55.50, NOW(), 'decrease', 3, 'Station A');

-- -------- STATION B - MARIA (Trend: VOLATILE ↕) --------
INSERT INTO fuel_prices (fuel_type, price_per_liter, date_updated, change_type, user_id, gas_station) 
VALUES 
('Gasoline', 57.80, DATE_SUB(NOW(), INTERVAL 28 DAY), 'stable', 4, 'Station B'),
('Diesel', 54.30, DATE_SUB(NOW(), INTERVAL 28 DAY), 'stable', 4, 'Station B'),
('Gasoline', 56.50, DATE_SUB(NOW(), INTERVAL 21 DAY), 'decrease', 4, 'Station B'),
('Diesel', 53.00, DATE_SUB(NOW(), INTERVAL 21 DAY), 'decrease', 4, 'Station B'),
('Gasoline', 59.00, DATE_SUB(NOW(), INTERVAL 14 DAY), 'increase', 4, 'Station B'),
('Diesel', 55.80, DATE_SUB(NOW(), INTERVAL 14 DAY), 'increase', 4, 'Station B'),
('Gasoline', 58.50, DATE_SUB(NOW(), INTERVAL 7 DAY), 'decrease', 4, 'Station B'),
('Diesel', 55.30, DATE_SUB(NOW(), INTERVAL 7 DAY), 'decrease', 4, 'Station B'),
('Gasoline', 59.25, NOW(), 'increase', 4, 'Station B'),
('Diesel', 55.80, NOW(), 'increase', 4, 'Station B');

-- -------- STATION C - PEDRO (Trend: UP ↑) --------
INSERT INTO fuel_prices (fuel_type, price_per_liter, date_updated, change_type, user_id, gas_station) 
VALUES 
('Gasoline', 58.00, DATE_SUB(NOW(), INTERVAL 28 DAY), 'stable', 5, 'Station C'),
('Diesel', 54.50, DATE_SUB(NOW(), INTERVAL 28 DAY), 'stable', 5, 'Station C'),
('Gasoline', 58.50, DATE_SUB(NOW(), INTERVAL 21 DAY), 'increase', 5, 'Station C'),
('Diesel', 55.00, DATE_SUB(NOW(), INTERVAL 21 DAY), 'increase', 5, 'Station C'),
('Gasoline', 59.50, DATE_SUB(NOW(), INTERVAL 14 DAY), 'increase', 5, 'Station C'),
('Diesel', 56.00, DATE_SUB(NOW(), INTERVAL 14 DAY), 'increase', 5, 'Station C'),
('Gasoline', 60.75, DATE_SUB(NOW(), INTERVAL 7 DAY), 'increase', 5, 'Station C'),
('Diesel', 57.25, DATE_SUB(NOW(), INTERVAL 7 DAY), 'increase', 5, 'Station C'),
('Gasoline', 61.50, NOW(), 'increase', 5, 'Station C'),
('Diesel', 58.00, NOW(), 'increase', 5, 'Station C');

-- -------- STATION D - ROSA (Trend: STABLE ≈) --------
INSERT INTO fuel_prices (fuel_type, price_per_liter, date_updated, change_type, user_id, gas_station) 
VALUES 
('Gasoline', 59.00, DATE_SUB(NOW(), INTERVAL 28 DAY), 'stable', 6, 'Station D'),
('Diesel', 55.50, DATE_SUB(NOW(), INTERVAL 28 DAY), 'stable', 6, 'Station D'),
('Gasoline', 59.00, DATE_SUB(NOW(), INTERVAL 21 DAY), 'stable', 6, 'Station D'),
('Diesel', 55.50, DATE_SUB(NOW(), INTERVAL 21 DAY), 'stable', 6, 'Station D'),
('Gasoline', 59.10, DATE_SUB(NOW(), INTERVAL 14 DAY), 'stable', 6, 'Station D'),
('Diesel', 55.60, DATE_SUB(NOW(), INTERVAL 14 DAY), 'stable', 6, 'Station D'),
('Gasoline', 59.00, DATE_SUB(NOW(), INTERVAL 7 DAY), 'stable', 6, 'Station D'),
('Diesel', 55.50, DATE_SUB(NOW(), INTERVAL 7 DAY), 'stable', 6, 'Station D'),
('Gasoline', 59.00, NOW(), 'stable', 6, 'Station D'),
('Diesel', 55.50, NOW(), 'stable', 6, 'Station D');

-- ====================== STEP 8: VERIFICATION QUERIES ======================

SELECT '=====================================' as '';
SELECT '✓ FUELWATCH DATABASE SETUP COMPLETE' as '';
SELECT '=====================================' as '';

SELECT '' as '';
SELECT '=== USERS CREATED ===' as Info;
SELECT user_id, full_name, username, CONCAT('Role: ', role) as role, gas_station 
FROM users 
ORDER BY user_id;

SELECT '' as '';
SELECT '=== LATEST FUEL PRICES BY STATION ===' as Info;
SELECT 
    fp.gas_station,
    fp.fuel_type,
    CONCAT('₱', FORMAT(fp.price_per_liter, 2)) as latest_price,
    fp.change_type as trend,
    DATE_FORMAT(fp.date_updated, '%Y-%m-%d') as date_recorded,
    u.full_name as recorded_by
FROM fuel_prices fp
JOIN users u ON fp.user_id = u.user_id
WHERE fp.date_updated = (
    SELECT MAX(date_updated) FROM fuel_prices fp2 
    WHERE fp2.gas_station = fp.gas_station 
    AND fp2.fuel_type = fp.fuel_type
)
ORDER BY fp.gas_station, fp.fuel_type;

SELECT '' as '';
SELECT '=== PRICE STATISTICS BY STATION ===' as Info;
SELECT 
    fp.gas_station,
    fp.fuel_type,
    CONCAT('₱', FORMAT(MIN(fp.price_per_liter), 2)) as lowest_price,
    CONCAT('₱', FORMAT(MAX(fp.price_per_liter), 2)) as highest_price,
    CONCAT('₱', FORMAT(AVG(fp.price_per_liter), 2)) as average_price,
    COUNT(*) as total_records
FROM fuel_prices fp
GROUP BY fp.gas_station, fp.fuel_type
ORDER BY fp.gas_station, fp.fuel_type;

SELECT '' as '';
SELECT '=== ADMIN LOGIN CREDENTIALS ===' as account_type;
SELECT CONCAT('Username: admin       | Password: admin123       | Role: ADMIN') as credentials
UNION ALL
SELECT CONCAT('Username: manager     | Password: manager123     | Role: ADMIN') as credentials;

SELECT '' as '';
SELECT '=== REGULAR USER LOGIN CREDENTIALS ===' as account_type;
SELECT CONCAT('Username: ajuan       | Password: 123            | Station: Station A') as credentials
UNION ALL
SELECT CONCAT('Username: maria       | Password: pass123        | Station: Station B') as credentials
UNION ALL
SELECT CONCAT('Username: pedro       | Password: pass123        | Station: Station C') as credentials
UNION ALL
SELECT CONCAT('Username: rosa        | Password: pass123        | Station: Station D') as credentials;

SELECT '' as '';
SELECT '=== PRICE TREND SUMMARY ===' as summary;
SELECT 'Station A (Juan):  58.50 → 60.00 → 59.00 (Started Low, Peaked, Now Down ↓)' as summary
UNION ALL
SELECT 'Station B (Maria): 57.80 → 56.50 → 59.25 (Volatile Market ↕)' as summary
UNION ALL
SELECT 'Station C (Pedro): 58.00 → 59.50 → 61.50 (Steady Upward Trend ↑)' as summary
UNION ALL
SELECT 'Station D (Rosa):  59.00 → 59.00 → 59.00 (Stable Market ≈)' as summary;

SELECT '' as '';
SELECT '✓ Database setup complete! You can now login to FuelWatch.' as message;


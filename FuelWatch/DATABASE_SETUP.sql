-- ============================================================================
-- FuelWatch Database Setup Script
-- ============================================================================
-- Run this entire script in MySQL Workbench or MySQL Command Line
-- to create the database and populate it with sample data
-- ============================================================================

-- Step 1: Create the database
CREATE DATABASE IF NOT EXISTS fuelwatch;
USE fuelwatch;

-- Step 2: Create the fuel_prices table
CREATE TABLE IF NOT EXISTS fuel_prices (
    id INT AUTO_INCREMENT PRIMARY KEY,
    fuel_type VARCHAR(50) NOT NULL,
    price_per_liter DECIMAL(10,2) NOT NULL,
    date_updated DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    change_type VARCHAR(20) DEFAULT 'No Change',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_fuel_type (fuel_type),
    INDEX idx_date_updated (date_updated DESC)
);

-- Step 3: Insert sample data for testing
-- NOTE: change_type is set to '0' for ALL entries - changes are calculated automatically!
-- Dashboard will calculate: current_price - previous_price = change
INSERT INTO fuel_prices (fuel_type, price_per_liter, date_updated, change_type) VALUES
-- MOST RECENT PRICES (TODAY - These will show in Dashboard) ✅
('Gasoline', 60.50, NOW(), '0'),
('Diesel', 54.25, NOW(), '0'),

-- Previous prices (for comparison/history) - change calculated automatically
('Gasoline', 58.50, DATE_SUB(NOW(), INTERVAL 1 HOUR), '0'),
('Diesel', 52.50, DATE_SUB(NOW(), INTERVAL 1 HOUR), '0'),

-- Daily history - ALL changes auto-calculated
('Gasoline', 57.00, DATE_SUB(NOW(), INTERVAL 1 DAY), '0'),
('Diesel', 52.00, DATE_SUB(NOW(), INTERVAL 1 DAY), '0'),

('Gasoline', 58.00, DATE_SUB(NOW(), INTERVAL 2 DAY), '0'),
('Diesel', 52.50, DATE_SUB(NOW(), INTERVAL 2 DAY), '0'),

('Gasoline', 57.00, DATE_SUB(NOW(), INTERVAL 3 DAY), '0'),
('Diesel', 52.00, DATE_SUB(NOW(), INTERVAL 3 DAY), '0'),

('Gasoline', 58.00, DATE_SUB(NOW(), INTERVAL 4 DAY), '0'),
('Diesel', 52.50, DATE_SUB(NOW(), INTERVAL 4 DAY), '0'),

('Gasoline', 57.00, DATE_SUB(NOW(), INTERVAL 5 DAY), '0'),
('Diesel', 52.00, DATE_SUB(NOW(), INTERVAL 5 DAY), '0'),

('Gasoline', 57.50, DATE_SUB(NOW(), INTERVAL 7 DAY), '0'),
('Diesel', 52.25, DATE_SUB(NOW(), INTERVAL 7 DAY), '0');

-- Step 4: Verify data was inserted correctly
-- These queries show the most recent prices (what Dashboard will display)
SELECT 'Database setup complete!' as Status;
SELECT COUNT(*) as TotalRecords FROM fuel_prices;

-- Show the MOST RECENT prices (these display in Dashboard) ✅
SELECT '=== MOST RECENT PRICES (Dashboard Display) ===' as Info;
SELECT 
    'Gasoline' as FuelType,
    (SELECT price_per_liter FROM fuel_prices WHERE fuel_type = 'Gasoline' ORDER BY date_updated DESC LIMIT 1) as MostRecentPrice,
    (SELECT date_updated FROM fuel_prices WHERE fuel_type = 'Gasoline' ORDER BY date_updated DESC LIMIT 1) as Timestamp
UNION ALL
SELECT 
    'Diesel' as FuelType,
    (SELECT price_per_liter FROM fuel_prices WHERE fuel_type = 'Diesel' ORDER BY date_updated DESC LIMIT 1) as MostRecentPrice,
    (SELECT date_updated FROM fuel_prices WHERE fuel_type = 'Diesel' ORDER BY date_updated DESC LIMIT 1) as Timestamp;

-- Show all data sorted by most recent (for verification) ✅
SELECT '=== ALL PRICES (Most Recent First) ===' as Info;
SELECT fuel_type, price_per_liter, date_updated, change_type FROM fuel_prices ORDER BY date_updated DESC;

-- ============================================================================
-- Optional: Reset data (use if you need to clear and restart)
-- ============================================================================
-- DELETE FROM fuel_prices;
-- ALTER TABLE fuel_prices AUTO_INCREMENT = 1;

-- ============================================================================
-- Database is ready! You can now:
-- 1. Update DatabaseConnection.vb with your credentials
-- 2. Set isDemoMode = False in MainForm.vb
-- 3. Run the FuelWatch application
-- ============================================================================

-- ============================================================================
-- COPY & PASTE THIS ENTIRE SCRIPT INTO MYSQL
-- ============================================================================

CREATE DATABASE IF NOT EXISTS fuelwatch;
USE fuelwatch;

CREATE TABLE IF NOT EXISTS fuel_prices (
    id INT AUTO_INCREMENT PRIMARY KEY,
    fuel_type VARCHAR(50) NOT NULL,
    price_per_liter DECIMAL(10,2) NOT NULL,
    date_updated DATETIME NOT NULL,
    change_type VARCHAR(20) DEFAULT 'No Change',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

INSERT INTO fuel_prices (fuel_type, price_per_liter, date_updated, change_type) VALUES
('Gasoline', 58.50, NOW(), 'Increase'),
('Diesel', 52.75, NOW(), 'No Change'),
('Gasoline', 58.25, DATE_SUB(NOW(), INTERVAL 1 DAY), 'Decrease'),
('Diesel', 52.50, DATE_SUB(NOW(), INTERVAL 1 DAY), 'Decrease'),
('Gasoline', 57.99, DATE_SUB(NOW(), INTERVAL 2 DAY), 'Decrease'),
('Diesel', 52.75, DATE_SUB(NOW(), INTERVAL 2 DAY), 'Increase'),
('Gasoline', 58.00, DATE_SUB(NOW(), INTERVAL 3 DAY), 'No Change'),
('Diesel', 52.25, DATE_SUB(NOW(), INTERVAL 3 DAY), 'Decrease'),
('Gasoline', 57.50, DATE_SUB(NOW(), INTERVAL 4 DAY), 'Decrease'),
('Diesel', 52.00, DATE_SUB(NOW(), INTERVAL 4 DAY), 'Decrease'),
('Gasoline', 58.75, DATE_SUB(NOW(), INTERVAL 5 DAY), 'Increase'),
('Diesel', 53.00, DATE_SUB(NOW(), INTERVAL 5 DAY), 'Increase'),
('Gasoline', 58.50, DATE_SUB(NOW(), INTERVAL 6 DAY), 'No Change'),
('Diesel', 52.75, DATE_SUB(NOW(), INTERVAL 6 DAY), 'No Change'),
('Gasoline', 58.25, DATE_SUB(NOW(), INTERVAL 7 DAY), 'Decrease');

SELECT 'Database setup complete!' as Status;
SELECT COUNT(*) as TotalRecords FROM fuel_prices;

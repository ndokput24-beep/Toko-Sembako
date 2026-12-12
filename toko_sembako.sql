-- Database: toko_sembako
-- Created for Toko Sembako Application
-- Import this file to your phpMyAdmin

CREATE DATABASE IF NOT EXISTS toko_sembako;
USE toko_sembako;

-- Table: users (for login)
CREATE TABLE IF NOT EXISTS users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    nama_lengkap VARCHAR(100) NOT NULL,
    role ENUM('admin', 'kasir') DEFAULT 'kasir',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Table: barang (items/products)
CREATE TABLE IF NOT EXISTS barang (
    kode_barang VARCHAR(20) PRIMARY KEY,
    nama_barang VARCHAR(100) NOT NULL,
    harga_beli DECIMAL(15,2) NOT NULL DEFAULT 0,
    harga_jual DECIMAL(15,2) NOT NULL DEFAULT 0,
    stok INT NOT NULL DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;


-- Table: transaksi (sales transactions)
CREATE TABLE IF NOT EXISTS transaksi (
    no_transaksi VARCHAR(20) PRIMARY KEY,
    tanggal DATETIME NOT NULL,
    user_id INT,
    total DECIMAL(15,2) NOT NULL DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Table: detail_transaksi (transaction details)
CREATE TABLE IF NOT EXISTS detail_transaksi (
    id INT AUTO_INCREMENT PRIMARY KEY,
    no_transaksi VARCHAR(20) NOT NULL,
    kode_barang VARCHAR(20) NOT NULL,
    nama_barang VARCHAR(100) NOT NULL,
    harga DECIMAL(15,2) NOT NULL,
    jumlah INT NOT NULL,
    subtotal DECIMAL(15,2) NOT NULL,
    FOREIGN KEY (no_transaksi) REFERENCES transaksi(no_transaksi) ON DELETE CASCADE,
    FOREIGN KEY (kode_barang) REFERENCES barang(kode_barang) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Insert default admin user
-- Password: admin123 (you should change this after first login)
INSERT INTO users (username, password, nama_lengkap, role) VALUES
('admin', 'admin123', 'Administrator', 'admin');

-- Insert sample data for testing
INSERT INTO barang (kode_barang, nama_barang, harga_beli, harga_jual, stok) VALUES
('BRG001', 'Beras Premium 5kg', 50000, 55000, 100),
('BRG002', 'Minyak Goreng 2L', 25000, 28000, 50),
('BRG003', 'Gula Pasir 1kg', 12000, 13500, 75),
('BRG004', 'Tepung Terigu 1kg', 10000, 11500, 60),
('BRG005', 'Kopi Bubuk 100g', 15000, 17000, 40);

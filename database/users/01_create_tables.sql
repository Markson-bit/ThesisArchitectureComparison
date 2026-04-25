DROP TABLE IF EXISTS user_addresses, users CASCADE;
CREATE TABLE users (id SERIAL PRIMARY KEY, first_name VARCHAR(100) NOT NULL, last_name VARCHAR(100) NOT NULL, email VARCHAR(200) NOT NULL UNIQUE, created_at TIMESTAMP NOT NULL DEFAULT NOW());
CREATE TABLE user_addresses (id SERIAL PRIMARY KEY, user_id INT NOT NULL REFERENCES users(id), city VARCHAR(100) NOT NULL, street VARCHAR(150) NOT NULL, postal_code VARCHAR(20) NOT NULL);
CREATE INDEX idx_user_addresses_user_id ON user_addresses(user_id);

DROP TABLE IF EXISTS reviews, shipments, payments, payment_methods, order_items, orders, user_addresses, products, categories, users CASCADE;

CREATE TABLE users (id SERIAL PRIMARY KEY, first_name VARCHAR(100) NOT NULL, last_name VARCHAR(100) NOT NULL, email VARCHAR(200) NOT NULL UNIQUE, created_at TIMESTAMP NOT NULL DEFAULT NOW());
CREATE TABLE user_addresses (id SERIAL PRIMARY KEY, user_id INT NOT NULL REFERENCES users(id), city VARCHAR(100) NOT NULL, street VARCHAR(150) NOT NULL, postal_code VARCHAR(20) NOT NULL);
CREATE TABLE categories (id SERIAL PRIMARY KEY, name VARCHAR(100) NOT NULL);
CREATE TABLE products (id SERIAL PRIMARY KEY, category_id INT NOT NULL REFERENCES categories(id), name VARCHAR(150) NOT NULL, price NUMERIC(12,2) NOT NULL, stock_quantity INT NOT NULL);
CREATE TABLE orders (id SERIAL PRIMARY KEY, user_id INT NOT NULL REFERENCES users(id), created_at TIMESTAMP NOT NULL DEFAULT NOW(), status VARCHAR(50) NOT NULL);
CREATE TABLE order_items (id SERIAL PRIMARY KEY, order_id INT NOT NULL REFERENCES orders(id), product_id INT NOT NULL REFERENCES products(id), quantity INT NOT NULL, unit_price NUMERIC(12,2) NOT NULL);
CREATE TABLE payment_methods (id SERIAL PRIMARY KEY, name VARCHAR(100) NOT NULL, provider VARCHAR(100) NOT NULL);
CREATE TABLE payments (id SERIAL PRIMARY KEY, order_id INT NOT NULL UNIQUE REFERENCES orders(id), payment_method_id INT NOT NULL REFERENCES payment_methods(id), amount NUMERIC(12,2) NOT NULL, status VARCHAR(50) NOT NULL, paid_at TIMESTAMP NOT NULL);
CREATE TABLE shipments (id SERIAL PRIMARY KEY, order_id INT NOT NULL UNIQUE REFERENCES orders(id), carrier VARCHAR(100) NOT NULL, tracking_number VARCHAR(100) NOT NULL, shipped_at TIMESTAMP NOT NULL);
CREATE TABLE reviews (id SERIAL PRIMARY KEY, user_id INT NOT NULL REFERENCES users(id), product_id INT NOT NULL REFERENCES products(id), rating INT NOT NULL CHECK (rating BETWEEN 1 AND 5), comment TEXT NOT NULL, created_at TIMESTAMP NOT NULL DEFAULT NOW());
CREATE INDEX idx_user_addresses_user_id ON user_addresses(user_id);
CREATE INDEX idx_orders_user_id ON orders(user_id);
CREATE INDEX idx_order_items_order_id ON order_items(order_id);
CREATE INDEX idx_order_items_product_id ON order_items(product_id);
CREATE INDEX idx_products_category_id ON products(category_id);
CREATE INDEX idx_payments_status ON payments(status);
CREATE INDEX idx_payments_method_id ON payments(payment_method_id);

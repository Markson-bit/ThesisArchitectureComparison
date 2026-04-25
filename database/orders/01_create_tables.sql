DROP TABLE IF EXISTS order_items, orders CASCADE;
CREATE TABLE orders (id SERIAL PRIMARY KEY, user_id INT NOT NULL, created_at TIMESTAMP NOT NULL DEFAULT NOW(), status VARCHAR(50) NOT NULL);
CREATE TABLE order_items (id SERIAL PRIMARY KEY, order_id INT NOT NULL REFERENCES orders(id), product_id INT NOT NULL, quantity INT NOT NULL, unit_price NUMERIC(12,2) NOT NULL);
CREATE INDEX idx_order_items_order_id ON order_items(order_id);
CREATE INDEX idx_orders_user_id ON orders(user_id);

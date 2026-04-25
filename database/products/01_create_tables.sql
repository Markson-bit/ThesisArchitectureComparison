DROP TABLE IF EXISTS products, categories CASCADE;
CREATE TABLE categories (id SERIAL PRIMARY KEY, name VARCHAR(100) NOT NULL);
CREATE TABLE products (id SERIAL PRIMARY KEY, category_id INT NOT NULL REFERENCES categories(id), name VARCHAR(150) NOT NULL, price NUMERIC(12,2) NOT NULL, stock_quantity INT NOT NULL);
CREATE INDEX idx_products_category_id ON products(category_id);

DROP TABLE IF EXISTS payments, payment_methods CASCADE;
CREATE TABLE payment_methods (id SERIAL PRIMARY KEY, name VARCHAR(100) NOT NULL, provider VARCHAR(100) NOT NULL);
CREATE TABLE payments (id SERIAL PRIMARY KEY, order_id INT NOT NULL UNIQUE, payment_method_id INT NOT NULL REFERENCES payment_methods(id), amount NUMERIC(12,2) NOT NULL, status VARCHAR(50) NOT NULL, paid_at TIMESTAMP NOT NULL);
CREATE INDEX idx_payments_status ON payments(status);
CREATE INDEX idx_payments_method_id ON payments(payment_method_id);

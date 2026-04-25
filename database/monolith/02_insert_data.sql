
INSERT INTO users (first_name,last_name,email,created_at) SELECT 'User'||g,'Test'||g,'user'||g||'@example.com',NOW()-(g||' minutes')::interval FROM generate_series(1,10000) g;
INSERT INTO user_addresses (user_id,city,street,postal_code) SELECT id,'City '||((id%100)+1),'Street '||id,LPAD((id%99999)::text,5,'0') FROM users;
INSERT INTO categories (name) SELECT 'Category '||g FROM generate_series(1,20) g;
INSERT INTO products (category_id,name,price,stock_quantity) SELECT ((g-1)%20)+1,'Product '||g,ROUND((10+random()*990)::numeric,2),(random()*1000)::int FROM generate_series(1,5000) g;
INSERT INTO orders (user_id,created_at,status) SELECT ((g-1)%10000)+1,NOW()-((g%365)||' days')::interval,CASE WHEN g%10=0 THEN 'Cancelled' WHEN g%3=0 THEN 'Processing' ELSE 'Completed' END FROM generate_series(1,50000) g;
INSERT INTO order_items (order_id,product_id,quantity,unit_price) SELECT o.id,((o.id+i)%5000)+1,((o.id+i)%5)+1,p.price FROM orders o CROSS JOIN generate_series(1,3) i JOIN products p ON p.id=((o.id+i)%5000)+1;
INSERT INTO payment_methods (name,provider) VALUES ('Card','Visa/Mastercard'),('Transfer','Bank'),('BLIK','BLIK'),('Wallet','Internal');
INSERT INTO payments (order_id,payment_method_id,amount,status,paid_at) SELECT o.id,((o.id-1)%4)+1,SUM(oi.quantity*oi.unit_price),CASE WHEN o.status='Cancelled' THEN 'Cancelled' ELSE 'Paid' END,o.created_at+interval '10 minutes' FROM orders o JOIN order_items oi ON oi.order_id=o.id GROUP BY o.id,o.status,o.created_at;
INSERT INTO shipments (order_id,carrier,tracking_number,shipped_at) SELECT id,CASE WHEN id%2=0 THEN 'DHL' ELSE 'InPost' END,'TRK-'||id,created_at+interval '1 day' FROM orders WHERE status='Completed';
INSERT INTO reviews (user_id,product_id,rating,comment,created_at) SELECT ((g-1)%10000)+1,((g-1)%5000)+1,((g-1)%5)+1,'Review text '||g,NOW()-((g%200)||' days')::interval FROM generate_series(1,30000) g;

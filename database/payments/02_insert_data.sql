INSERT INTO payment_methods (name,provider) VALUES ('Card','Visa/Mastercard'),('Transfer','Bank'),('BLIK','BLIK'),('Wallet','Internal');
INSERT INTO payments (order_id,payment_method_id,amount,status,paid_at) SELECT g,((g-1)%4)+1,ROUND((20+random()*5000)::numeric,2),CASE WHEN g%10=0 THEN 'Cancelled' ELSE 'Paid' END,NOW()-((g%365)||' days')::interval FROM generate_series(1,50000) g;

INSERT INTO users (first_name,last_name,email,created_at) SELECT 'User'||g,'Test'||g,'user'||g||'@example.com',NOW()-(g||' minutes')::interval FROM generate_series(1,10000) g;
INSERT INTO user_addresses (user_id,city,street,postal_code) SELECT id,'City '||((id%100)+1),'Street '||id,LPAD((id%99999)::text,5,'0') FROM users;

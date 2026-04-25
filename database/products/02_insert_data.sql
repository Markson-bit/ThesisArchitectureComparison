INSERT INTO categories (name) SELECT 'Category '||g FROM generate_series(1,20) g;
INSERT INTO products (category_id,name,price,stock_quantity) SELECT ((g-1)%20)+1,'Product '||g,ROUND((10+random()*990)::numeric,2),(random()*1000)::int FROM generate_series(1,5000) g;

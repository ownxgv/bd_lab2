-- data.sql
INSERT INTO products (name, price) VALUES ('Smartphone X', 15000.00);

INSERT INTO users (email) VALUES ('ivan@example.com');
INSERT INTO users (email) VALUES ('olga@example.com');
INSERT INTO users (email) VALUES ('user3@example.com');
INSERT INTO users (email) VALUES ('user4@example.com');

INSERT INTO reviews (product_id, user_id, rating, text)
VALUES (1, 1, 5, 'Great phone');

INSERT INTO reviews (product_id, user_id, rating, text)
VALUES (1, 2, 4, 'Good price and quality');

INSERT INTO reviews (product_id, user_id, rating, text)
SELECT
    1,
    (1 + (random() * 3)::int),
    1 + (random() * 4)::int,
    'Auto generated review ' || gs::text
FROM generate_series(1, 10000) AS gs;

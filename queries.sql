-- queries.sql
SELECT r.id, u.email, r.rating, r.text, r.created_at
FROM reviews r
JOIN users u ON r.user_id = u.id
WHERE r.product_id = 1;

INSERT INTO reviews (product_id, user_id, rating, text)
VALUES (1, 1, 5, 'New SQL review');

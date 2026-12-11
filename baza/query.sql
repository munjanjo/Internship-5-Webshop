SELECT c.first_name,c.last_name,COUNT(o_i.product_id) AS item_count,SUM(o_i.quantity*p.price) AS total_price
FROM orders o
JOIN customers c ON c.id=o.customer_id
JOIN order_items o_i ON o_i.order_id=o.id
JOIN products p ON o_i.product_id=p.id
GROUP BY o.id, c.first_name, c.last_name;

SELECT p.name, p.category, SUM(o_i.quantity) AS total_sold
FROM order_items o_i
JOIN products p ON o_i.product_id=p.id
GROUP BY p.name, p.category, p.id
ORDER BY total_sold DESC
LIMIT 5;

CREATE OR REPLACE FUNCTION decrease_stock()
RETURNS TRIGGER AS $$
DECLARE
    current_stock INT;
BEGIN
    SELECT stock_quantity INTO current_stock
    FROM products
    WHERE id = NEW.product_id;

    IF current_stock < NEW.quantity THEN
        RAISE EXCEPTION 'Nema dovoljno proizvoda na stanju (na stanju: %, trazeno: %)', current_stock, NEW.quantity;
    END IF;

    UPDATE products
    SET stock_quantity = stock_quantity - NEW.quantity
    WHERE id = NEW.product_id;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_decrease_stock
AFTER INSERT ON order_items
FOR EACH ROW
EXECUTE FUNCTION decrease_stock();

CREATE OR REPLACE FUNCTION customer_total_spent(p_customer_id UUID)
RETURNS DECIMAL AS $$
BEGIN
RETURN (
	SELECT COALESCE(SUM(o_i.quantity*p.price),0)
	FROM orders o
	JOIN order_items o_i ON o_i.order_id=o.id
	JOIN products p ON p.id=o_i.product_id
	WHERE o.customer_id=p_customer_id
	
);
END;
$$ LANGUAGE plpgsql;

SELECT customer_total_spent('b153f739-2711-4181-9ca4-198f4ca61d46');

 CREATE INDEX idx_orders_purchase_date ON orders(purchase_date);

SELECT \*
FROM orders
WHERE purchase_date >= '2025-01-01'
AND purchase_date < '2026-01-01';

 CREATE INDEX idx_order_items_prouct_id ON order_items(product_id);

SELECT p.name,
COUNT(o_i.id) AS items_sold
FROM products p
LEFT JOIN order_items o_i ON o_i.product_id=p.id
GROUP BY p.id,p.name
ORDER BY items_sold DESC;

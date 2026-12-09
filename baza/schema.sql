CREATE TYPE category_type AS ENUM('Elektronika','Periferija','Software','Ostalo');

CREATE TABLE customers(
	id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
	email VARCHAR(200) NOT NULL UNIQUE CHECK(email LIKE '%@%'),
	first_name VARCHAR(200) NOT NULL,
	last_name VARCHAR(200) NOT NULL
);
CREATE TABLE products(
	id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
	name VARCHAR(200) NOT NULL,
	category category_type NOT NULL,
	price decimal NOT NULL CHECK (price>0),
	stock_quantity int NOT NULL CHECK(stock_quantity>=0)
);
CREATE TYPE order_status AS ENUM('U_obradi','Poslano','Dostavljeno','Otkazano');
CREATE TABLE orders(
	id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
	customer_id UUID NOT NULL REFERENCES customers(id),
    purchase_date DATE NOT NULL DEFAULT CURRENT_DATE,
	status order_status NOT NULL
);
CREATE TABLE order_items(
	id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
	product_id UUID NOT NULL REFERENCES products(id),
	order_id UUID NOT NULL REFERENCES orders(id),
	quantity INT NOT NULL CHECK(quantity>0)
	
);

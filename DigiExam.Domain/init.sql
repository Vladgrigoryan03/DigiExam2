--creating customers table

CREATE TABLE customers (
    id SERIAL PRIMARY KEY,
    first_name VARCHAR(200) NOT NULL,
    last_name VARCHAR(200) NOT NULL,
    email VARCHAR(200) NOT NULL UNIQUE,
    balance NUMERIC(18,2) NOT NULL DEFAULT 0
);


--creating histories table

CREATE TABLE histories (
    id SERIAL PRIMARY KEY,

    sender_customer_id INT NOT NULL,
    operation_type VARCHAR(50) NOT NULL,

    amount NUMERIC(18,2) NOT NULL CHECK (amount > 0),
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_histories_sender_customer
        FOREIGN KEY (sender_customer_id)
        REFERENCES customers(id)
        ON DELETE RESTRICT

    CREATE INDEX idx_histories_sender_customer_id
    ON histories(sender_customer_id);

    CREATE INDEX idx_histories_operation_type
    ON histories(operation_type)
);




-- =============================================================
-- Oracle variant of tests/test-database-structure.sql
--
-- Oracle's schema is the connected user (SQLNATIVE), so the tables
-- are created in that schema and are not schema-prefixed.
--
-- Type mapping:
--   INTEGER      -> NUMBER(10)
--   SMALLINT     -> NUMBER(5)
--   BIGINT       -> NUMBER(19)
--   NUMERIC(10,2)-> NUMBER(10,2)
--   MONEY        -> NUMBER(12,2)
--   REAL         -> BINARY_FLOAT
--   BOOLEAN      -> NUMBER(1)      (Oracle has no boolean before 23c)
--   BYTEA        -> BLOB
--   UUID         -> VARCHAR2(36)
--   JSONB/JSON   -> NCLOB  (a CLOB keeps the bytes of the database
--                charset, so the text is mangled on insert)
--   XML          -> XMLTYPE
--   INET         -> VARCHAR2(45)
--   POINT        -> VARCHAR2(50)  (SDO_GEOMETRY needs the spatial extension and
--                                returns a geometry object, not a string)
--   INTERVAL     -> INTERVAL DAY TO SECOND
--   TIMESTAMPTZ  -> TIMESTAMP WITH TIME ZONE
--   BIT(3)       -> NUMBER(3)
--   TIME         -> INTERVAL DAY TO SECOND
-- =============================================================

-- ---------- books -------------------------------------------------

CREATE TABLE books (
    book_id           NUMBER(10)      PRIMARY KEY,
    title             VARCHAR2(255)   NOT NULL,
    author            VARCHAR2(255),
    publish_year      NUMBER(10),
    publisher         VARCHAR2(255),

    "Book Price"      NUMBER(10,2),
    "book-edition"    NUMBER(5),
    "BookAvailable"   NUMBER(1),
    cover_image       BLOB,
    "WEIGHT_KG"       BINARY_FLOAT,
    externalId        VARCHAR2(36),
    "Book Metadata"   NCLOB,
    tags              NCLOB,
    language_code     CHAR(2),
    "Summary XML"     XMLTYPE
);

CREATE SEQUENCE books_book_id_seq START WITH 1 INCREMENT BY 1 NOCACHE NOCYCLE;

CREATE TRIGGER books_book_id_trg
BEFORE INSERT ON books
FOR EACH ROW
WHEN (NEW.book_id IS NULL)
BEGIN
    SELECT books_book_id_seq.NEXTVAL INTO :NEW.book_id FROM dual;
END;
/

-- ---------- members -----------------------------------------------

CREATE TABLE members (
    member_id         NUMBER(10)      PRIMARY KEY,
    first_name        VARCHAR2(100),
    last_name         VARCHAR2(100),
    membership_date   DATE,
    status            VARCHAR2(20),

    "LoyaltyPoints"   NUMBER(19),
    preferences       NCLOB,
    "last-login-ip"   VARCHAR2(45),
    "Home Location"   VARCHAR2(50)
);

CREATE SEQUENCE members_member_id_seq START WITH 1 INCREMENT BY 1 NOCACHE NOCYCLE;

CREATE TRIGGER members_member_id_trg
BEFORE INSERT ON members
FOR EACH ROW
WHEN (NEW.member_id IS NULL)
BEGIN
    SELECT members_member_id_seq.NEXTVAL INTO :NEW.member_id FROM dual;
END;
/

-- ---------- reviews -----------------------------------------------

CREATE TABLE reviews (
    member_id         NUMBER(10),
    book_id           NUMBER(10),
    rating            NUMBER(10)      CHECK (rating BETWEEN 1 AND 5),
    "COMMENT"         NCLOB,
    created_at        TIMESTAMP       DEFAULT SYSTIMESTAMP,

    "Updated At"      TIMESTAMP WITH TIME ZONE,
    "Helpful Flags"   NUMBER(3),

    PRIMARY KEY (member_id, book_id),
    FOREIGN KEY (member_id) REFERENCES members(member_id),
    FOREIGN KEY (book_id)   REFERENCES books(book_id)
);

-- ---------- review_ratings ----------------------------------------

CREATE TABLE review_ratings (
    review_member_id  NUMBER(10),
    review_book_id    NUMBER(10),
    rater_id          NUMBER(10),
    rating            NUMBER(10)      CHECK (rating BETWEEN 1 AND 5),

    PRIMARY KEY (review_member_id, review_book_id, rater_id),
    FOREIGN KEY (review_member_id, review_book_id)
        REFERENCES reviews(member_id, book_id),
    FOREIGN KEY (rater_id) REFERENCES members(member_id)
);

-- ---------- external reviews --------------------------------------
-- The primary key of this table is made of two VARCHAR2 columns, and the
-- table name itself contains a space, so both the quoting of the
-- identifiers and the composite key have to be handled by the generator.

CREATE TABLE "external reviews" (
    source_id         VARCHAR2(100),
    source_type       VARCHAR2(100),
    rating            NUMBER(10)      CHECK (rating BETWEEN 1 AND 5),
    "COMMENT"         NCLOB,
    created_at        TIMESTAMP       DEFAULT SYSTIMESTAMP,

    PRIMARY KEY (source_id, source_type)
);

-- ---------- loans -------------------------------------------------

CREATE TABLE loans (
    loan_id           NUMBER(10)      PRIMARY KEY,
    book_id           NUMBER(10),
    member_id         NUMBER(10),
    loan_date         DATE,
    due_date          DATE,
    return_date       DATE,

    "Fine Amount"     NUMBER(12,2),
    max_duration      INTERVAL DAY TO SECOND,
    "ReminderTime"    INTERVAL DAY TO SECOND,

    FOREIGN KEY (book_id)   REFERENCES books(book_id),
    FOREIGN KEY (member_id) REFERENCES members(member_id)
);

CREATE SEQUENCE loans_loan_id_seq START WITH 1 INCREMENT BY 1 NOCACHE NOCYCLE;

CREATE TRIGGER loans_loan_id_trg
BEFORE INSERT ON loans
FOR EACH ROW
WHEN (NEW.loan_id IS NULL)
BEGIN
    SELECT loans_loan_id_seq.NEXTVAL INTO :NEW.loan_id FROM dual;
END;
/

-- ---------- view --------------------------------------------------

CREATE VIEW vw_book_rating_summary AS
SELECT b.book_id,
       COUNT(r.member_id) AS review_count,
       AVG(r.rating)      AS average_rating
FROM   books b
LEFT JOIN reviews r ON r.book_id = b.book_id
GROUP  BY b.book_id;

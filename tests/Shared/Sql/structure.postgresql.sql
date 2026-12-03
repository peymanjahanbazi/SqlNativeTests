-- =============================================================
-- PostgreSQL variant of tests/test-database-structure.sql
--
-- The same structure is created twice: once in the default schema
-- (public) and once in the "library" schema, so the code generator
-- produces schema-qualified models for both.
--
-- The single column keys are SERIAL columns, so the database assigns
-- them when a row is inserted without one.
-- =============================================================

-- ---------- default schema (public) -----------------------------

CREATE TABLE books (
    book_id           SERIAL        PRIMARY KEY,
    title             VARCHAR(255)  NOT NULL,
    author            VARCHAR(255),
    publish_year      INTEGER,
    publisher         VARCHAR(255),

    "Book Price"      NUMERIC(10,2),
    "book-edition"    SMALLINT,
    "BookAvailable"   BOOLEAN,
    cover_image       BYTEA,
    "WEIGHT_KG"       REAL,
    "externalId"      UUID,
    "Book Metadata"   JSONB,
    tags              TEXT[],
    language_code     CHAR(2),
    "Summary XML"     XML
);

CREATE TABLE members (
    member_id         SERIAL        PRIMARY KEY,
    first_name        VARCHAR(100),
    last_name         VARCHAR(100),
    membership_date   DATE,
    status            VARCHAR(20),

    "LoyaltyPoints"   BIGINT,
    preferences       JSON,
    "last-login-ip"   INET,
    "Home Location"   POINT
);

CREATE TABLE reviews (
    member_id         INTEGER,
    book_id           INTEGER,
    rating            INTEGER        CHECK (rating BETWEEN 1 AND 5),
    comment           TEXT,
    created_at        TIMESTAMP      DEFAULT CURRENT_TIMESTAMP,

    "Updated At"      TIMESTAMPTZ,
    "Helpful Flags"   BIT(3),

    PRIMARY KEY (member_id, book_id),
    FOREIGN KEY (member_id) REFERENCES members(member_id),
    FOREIGN KEY (book_id)   REFERENCES books(book_id)
);

CREATE TABLE review_ratings (
    review_member_id  INTEGER,
    review_book_id    INTEGER,
    rater_id          INTEGER,
    rating            INTEGER CHECK (rating BETWEEN 1 AND 5),

    PRIMARY KEY (review_member_id, review_book_id, rater_id),
    FOREIGN KEY (review_member_id, review_book_id)
        REFERENCES reviews(member_id, book_id),
    FOREIGN KEY (rater_id) REFERENCES members(member_id)
);

-- The primary key of this table is made of two VARCHAR columns, and the
-- table name itself contains a space, so both the quoting of the
-- identifiers and the composite key have to be handled by the generator.
CREATE TABLE "external reviews" (
    source_id         VARCHAR(100),
    source_type       VARCHAR(100),
    rating            INTEGER        CHECK (rating BETWEEN 1 AND 5),
    comment           TEXT,
    created_at        TIMESTAMP      DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (source_id, source_type)
);

CREATE TABLE loans (
    loan_id           SERIAL        PRIMARY KEY,
    book_id           INTEGER,
    member_id         INTEGER,
    loan_date         DATE,
    due_date          DATE,
    return_date       DATE,

    "Fine Amount"     NUMERIC(12,2),
    max_duration      INTERVAL,
    "ReminderTime"    TIME,

    FOREIGN KEY (book_id)   REFERENCES books(book_id),
    FOREIGN KEY (member_id) REFERENCES members(member_id)
);

CREATE VIEW vw_book_rating_summary AS
SELECT b.book_id,
       COUNT(r.member_id) AS review_count,
       AVG(r.rating)      AS average_rating
FROM   books b
LEFT JOIN reviews r ON r.book_id = b.book_id
GROUP  BY b.book_id;

-- ---------- library schema ---------------------------------------

CREATE SCHEMA library;

CREATE TABLE library.books (
    book_id           SERIAL        PRIMARY KEY,
    title             VARCHAR(255)  NOT NULL,
    author            VARCHAR(255),
    publish_year      INTEGER,
    publisher         VARCHAR(255),

    "Book Price"      NUMERIC(10,2),
    "book-edition"    SMALLINT,
    "BookAvailable"   BOOLEAN,
    cover_image       BYTEA,
    "WEIGHT_KG"       REAL,
    "externalId"      UUID,
    "Book Metadata"   JSONB,
    tags              TEXT[],
    language_code     CHAR(2),
    "Summary XML"     XML
);

CREATE TABLE library.members (
    member_id         SERIAL        PRIMARY KEY,
    first_name        VARCHAR(100),
    last_name         VARCHAR(100),
    membership_date   DATE,
    status            VARCHAR(20),

    "LoyaltyPoints"   BIGINT,
    preferences       JSON,
    "last-login-ip"   INET,
    "Home Location"   POINT
);

CREATE TABLE library.reviews (
    member_id         INTEGER,
    book_id           INTEGER,
    rating            INTEGER        CHECK (rating BETWEEN 1 AND 5),
    comment           TEXT,
    created_at        TIMESTAMP      DEFAULT CURRENT_TIMESTAMP,

    "Updated At"      TIMESTAMPTZ,
    "Helpful Flags"   BIT(3),

    PRIMARY KEY (member_id, book_id),
    FOREIGN KEY (member_id) REFERENCES library.members(member_id),
    FOREIGN KEY (book_id)   REFERENCES library.books(book_id)
);

CREATE TABLE library.review_ratings (
    review_member_id  INTEGER,
    review_book_id    INTEGER,
    rater_id          INTEGER,
    rating            INTEGER CHECK (rating BETWEEN 1 AND 5),

    PRIMARY KEY (review_member_id, review_book_id, rater_id),
    FOREIGN KEY (review_member_id, review_book_id)
        REFERENCES library.reviews(member_id, book_id),
    FOREIGN KEY (rater_id) REFERENCES library.members(member_id)
);

CREATE TABLE library."external reviews" (
    source_id         VARCHAR(100),
    source_type       VARCHAR(100),
    rating            INTEGER        CHECK (rating BETWEEN 1 AND 5),
    comment           TEXT,
    created_at        TIMESTAMP      DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (source_id, source_type)
);

CREATE TABLE library.loans (
    loan_id           SERIAL        PRIMARY KEY,
    book_id           INTEGER,
    member_id         INTEGER,
    loan_date         DATE,
    due_date          DATE,
    return_date       DATE,

    "Fine Amount"     NUMERIC(12,2),
    max_duration      INTERVAL,
    "ReminderTime"    TIME,

    FOREIGN KEY (book_id)   REFERENCES library.books(book_id),
    FOREIGN KEY (member_id) REFERENCES library.members(member_id)
);

CREATE VIEW library.vw_book_rating_summary AS
SELECT b.book_id,
       COUNT(r.member_id) AS review_count,
       AVG(r.rating)      AS average_rating
FROM   library.books b
LEFT JOIN library.reviews r ON r.book_id = b.book_id
GROUP  BY b.book_id;

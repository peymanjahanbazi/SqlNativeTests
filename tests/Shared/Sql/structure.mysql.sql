-- =============================================================
-- MySQL variant of tests/test-database-structure.sql
--
-- MySQL has no schemas, so the structure is created once in the
-- database. Types are mapped to their MySQL equivalents:
--   BYTEA      -> LONGBLOB
--   UUID       -> VARCHAR(36)   (CHAR(36) would be auto-detected as a GUID
--                                by MySqlConnector and read back as a Guid)
--   JSONB/JSON -> JSON
--   TEXT[]     -> JSON
--   XML        -> LONGTEXT
--   INET       -> VARCHAR(45)
--   POINT      -> JSON
--   MONEY      -> DECIMAL(12,2)
--   INTERVAL   -> TIME
--   TIMESTAMPTZ-> TIMESTAMP
--   BIT(3)     -> BIT(3)
-- =============================================================

CREATE TABLE books (
    book_id           INTEGER       PRIMARY KEY AUTO_INCREMENT,
    title             VARCHAR(255)  NOT NULL,
    author            VARCHAR(255),
    publish_year      INTEGER,
    publisher         VARCHAR(255),

    `Book Price`      DECIMAL(10,2),
    `book-edition`    SMALLINT,
    `BookAvailable`   TINYINT(1),
    cover_image       LONGBLOB,
    `WEIGHT_KG`       FLOAT,
    externalId        VARCHAR(36),
    `Book Metadata`   JSON,
    tags              JSON,
    language_code     CHAR(2),
    `Summary XML`     LONGTEXT
);

CREATE TABLE members (
    member_id         INTEGER        PRIMARY KEY AUTO_INCREMENT,
    first_name        VARCHAR(100),
    last_name         VARCHAR(100),
    membership_date   DATE,
    status            VARCHAR(20),

    `LoyaltyPoints`   BIGINT,
    preferences       JSON,
    `last-login-ip`   VARCHAR(45),
    `Home Location`   JSON
);

CREATE TABLE reviews (
    member_id         INTEGER,
    book_id           INTEGER,
    rating            INTEGER        CHECK (rating BETWEEN 1 AND 5),
    comment           TEXT,
    created_at        TIMESTAMP      DEFAULT CURRENT_TIMESTAMP,

    `Updated At`      TIMESTAMP,
    `Helpful Flags`   BIT(3),

    PRIMARY KEY (member_id, book_id),
    FOREIGN KEY (member_id) REFERENCES members(member_id),
    FOREIGN KEY (book_id)   REFERENCES books(book_id)
);

-- The primary key of this table is made of two VARCHAR columns, and the
-- table name itself contains a space, so both the quoting of the
-- identifiers and the composite key have to be handled by the generator.
CREATE TABLE `external reviews` (
    source_id         VARCHAR(100),
    source_type       VARCHAR(100),
    rating            INTEGER        CHECK (rating BETWEEN 1 AND 5),
    comment           TEXT,
    created_at        TIMESTAMP      DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (source_id, source_type)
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

CREATE TABLE loans (
    loan_id           INTEGER       PRIMARY KEY AUTO_INCREMENT,
    book_id           INTEGER,
    member_id         INTEGER,
    loan_date         DATE,
    due_date          DATE,
    return_date       DATE,

    `Fine Amount`     DECIMAL(12,2),
    max_duration      TIME,
    `ReminderTime`    TIME,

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

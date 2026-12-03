-- =============================================================
-- SQL Server variant of tests/test-database-structure.sql
--
-- The same structure is created twice: once in the "dbo" schema
-- and once in the "library" schema.
--
-- Type mapping:
--   BYTEA      -> VARBINARY(MAX)
--   UUID       -> UNIQUEIDENTIFIER
--   JSONB/JSON -> NVARCHAR(MAX)
--   TEXT[]     -> NVARCHAR(MAX)
--   XML        -> XML
--   INET       -> NVARCHAR(45)
--   POINT      -> NVARCHAR(MAX)
--   MONEY      -> DECIMAL(12,2)
--   INTERVAL   -> TIME
--   TIMESTAMPTZ-> DATETIMEOFFSET
--   BIT(3)     -> BINARY(3)
--   REAL       -> REAL
-- =============================================================

-- ---------- dbo schema --------------------------------------------

CREATE TABLE dbo.books (
    book_id           INTEGER       PRIMARY KEY,
    title             VARCHAR(255)  NOT NULL,
    author            VARCHAR(255),
    publish_year      INTEGER,
    publisher         VARCHAR(255),

    [Book Price]      DECIMAL(10,2),
    [book-edition]    SMALLINT,
    [BookAvailable]   BIT,
    cover_image       VARBINARY(MAX),
    [WEIGHT_KG]       REAL,
    externalId        UNIQUEIDENTIFIER,
    [Book Metadata]   NVARCHAR(MAX),
    tags              NVARCHAR(MAX),
    language_code     CHAR(2),
    [Summary XML]     XML
);

CREATE TABLE dbo.members (
    member_id         INTEGER        PRIMARY KEY,
    first_name        VARCHAR(100),
    last_name         VARCHAR(100),
    membership_date   DATE,
    status            VARCHAR(20),

    [LoyaltyPoints]   BIGINT,
    preferences       NVARCHAR(MAX),
    [last-login-ip]   NVARCHAR(45),
    [Home Location]   NVARCHAR(MAX)
);

CREATE TABLE dbo.reviews (
    member_id         INTEGER,
    book_id           INTEGER,
    rating            INTEGER        CHECK (rating BETWEEN 1 AND 5),
    comment           NVARCHAR(MAX),
    created_at        DATETIME2      DEFAULT SYSDATETIME(),

    [Updated At]      DATETIMEOFFSET,
    [Helpful Flags]   BINARY(3),

    PRIMARY KEY (member_id, book_id),
    FOREIGN KEY (member_id) REFERENCES dbo.members(member_id),
    FOREIGN KEY (book_id)   REFERENCES dbo.books(book_id)
);

CREATE TABLE dbo.review_ratings (
    review_member_id  INTEGER,
    review_book_id    INTEGER,
    rater_id          INTEGER,
    rating            INTEGER CHECK (rating BETWEEN 1 AND 5),

    PRIMARY KEY (review_member_id, review_book_id, rater_id),
    FOREIGN KEY (review_member_id, review_book_id)
        REFERENCES dbo.reviews(member_id, book_id),
    FOREIGN KEY (rater_id) REFERENCES dbo.members(member_id)
);

-- The primary key of this table is made of two VARCHAR columns, and the
-- table name itself contains a space, so both the quoting of the
-- identifiers and the composite key have to be handled by the generator.
CREATE TABLE dbo.[external reviews] (
    source_id         VARCHAR(100),
    source_type       VARCHAR(100),
    rating            INTEGER        CHECK (rating BETWEEN 1 AND 5),
    comment           NVARCHAR(MAX),
    created_at        DATETIME2      DEFAULT SYSDATETIME(),

    PRIMARY KEY (source_id, source_type)
);

CREATE TABLE dbo.loans (
    loan_id           INTEGER       PRIMARY KEY,
    book_id           INTEGER,
    member_id         INTEGER,
    loan_date         DATE,
    due_date          DATE,
    return_date       DATE,

    [Fine Amount]     DECIMAL(12,2),
    max_duration      TIME,
    [ReminderTime]    TIME,

    FOREIGN KEY (book_id)   REFERENCES dbo.books(book_id),
    FOREIGN KEY (member_id) REFERENCES dbo.members(member_id)
);

CREATE VIEW dbo.vw_book_rating_summary AS
SELECT b.book_id,
       COUNT(r.member_id) AS review_count,
       AVG(CONVERT(FLOAT, r.rating)) AS average_rating
FROM   dbo.books b
LEFT JOIN dbo.reviews r ON r.book_id = b.book_id
GROUP  BY b.book_id;

-- ---------- library schema ----------------------------------------

CREATE SCHEMA library;

CREATE TABLE library.books (
    book_id           INTEGER       PRIMARY KEY,
    title             VARCHAR(255)  NOT NULL,
    author            VARCHAR(255),
    publish_year      INTEGER,
    publisher         VARCHAR(255),

    [Book Price]      DECIMAL(10,2),
    [book-edition]    SMALLINT,
    [BookAvailable]   BIT,
    cover_image       VARBINARY(MAX),
    [WEIGHT_KG]       REAL,
    externalId        UNIQUEIDENTIFIER,
    [Book Metadata]   NVARCHAR(MAX),
    tags              NVARCHAR(MAX),
    language_code     CHAR(2),
    [Summary XML]     XML
);

CREATE TABLE library.members (
    member_id         INTEGER        PRIMARY KEY,
    first_name        VARCHAR(100),
    last_name         VARCHAR(100),
    membership_date   DATE,
    status            VARCHAR(20),

    [LoyaltyPoints]   BIGINT,
    preferences       NVARCHAR(MAX),
    [last-login-ip]   NVARCHAR(45),
    [Home Location]   NVARCHAR(MAX)
);

CREATE TABLE library.reviews (
    member_id         INTEGER,
    book_id           INTEGER,
    rating            INTEGER        CHECK (rating BETWEEN 1 AND 5),
    comment           NVARCHAR(MAX),
    created_at        DATETIME2      DEFAULT SYSDATETIME(),

    [Updated At]      DATETIMEOFFSET,
    [Helpful Flags]   BINARY(3),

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

CREATE TABLE library.[external reviews] (
    source_id         VARCHAR(100),
    source_type       VARCHAR(100),
    rating            INTEGER        CHECK (rating BETWEEN 1 AND 5),
    comment           NVARCHAR(MAX),
    created_at        DATETIME2      DEFAULT SYSDATETIME(),

    PRIMARY KEY (source_id, source_type)
);

CREATE TABLE library.loans (
    loan_id           INTEGER       PRIMARY KEY,
    book_id           INTEGER,
    member_id         INTEGER,
    loan_date         DATE,
    due_date          DATE,
    return_date       DATE,

    [Fine Amount]     DECIMAL(12,2),
    max_duration      TIME,
    [ReminderTime]    TIME,

    FOREIGN KEY (book_id)   REFERENCES library.books(book_id),
    FOREIGN KEY (member_id) REFERENCES library.members(member_id)
);

CREATE VIEW library.vw_book_rating_summary AS
SELECT b.book_id,
       COUNT(r.member_id) AS review_count,
       AVG(CONVERT(FLOAT, r.rating)) AS average_rating
FROM   library.books b
LEFT JOIN library.reviews r ON r.book_id = b.book_id
GROUP  BY b.book_id;

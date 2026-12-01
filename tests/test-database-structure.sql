-- PostgreSQL
-- =============================================================
-- Library test fixture – each NEW column introduces exactly one
-- NEW data type; identifier naming mixes spaces / dashes /
-- underscores / camelCase / capitals for code-generator testing.
-- =============================================================

-- Custom enum type (used only once, on members.status)
CREATE TYPE member_status AS ENUM ('active', 'inactive', 'suspended');

-- ---------- books -------------------------------------------------
CREATE TABLE books (
    book_id           INTEGER       PRIMARY KEY,
    title             VARCHAR(255)  NOT NULL,
    author            VARCHAR(255),
    publish_year      INTEGER,
    publisher         VARCHAR(255),

    -- ---- new columns (type coverage, each used once) ----
    "Book Price"      NUMERIC(10,2),   -- NUMERIC / DECIMAL
    "book-edition"    SMALLINT,        -- SMALLINT
    "BookAvailable"   BOOLEAN,         -- BOOLEAN
    cover_image       BYTEA,           -- BYTEA
    "WEIGHT_KG"       REAL,            -- REAL (FLOAT4)
    "externalId"      UUID,            -- UUID
    "Book Metadata"   JSONB,           -- JSONB
    tags              TEXT[],          -- ARRAY of TEXT
    language_code     CHAR(2),         -- CHAR(n) fixed-length
    "Summary XML"     XML              -- XML
);

-- ---------- members -----------------------------------------------
CREATE TABLE members (
    member_id         INTEGER        PRIMARY KEY,
    first_name        VARCHAR(100),
    last_name         VARCHAR(100),
    membership_date   DATE,
    status            member_status,

    -- ---- new columns ----
    "LoyaltyPoints"   BIGINT,          -- BIGINT
    preferences       JSON,            -- JSON (distinct from JSONB)
    "last-login-ip"   INET,            -- INET
    "Home Location"   POINT            -- POINT
);

-- ---------- reviews -----------------------------------------------
CREATE TABLE reviews (
    member_id         INTEGER,
    book_id           INTEGER,
    rating            INTEGER        CHECK (rating BETWEEN 1 AND 5),
    comment           TEXT,
    created_at        TIMESTAMP      DEFAULT CURRENT_TIMESTAMP,

    -- ---- new columns ----
    "Updated At"      TIMESTAMPTZ,     -- TIMESTAMP WITH TIME ZONE
    "Helpful Flags"   BIT(3),          -- BIT(n)

    PRIMARY KEY (member_id, book_id),
    FOREIGN KEY (member_id) REFERENCES members(member_id),
    FOREIGN KEY (book_id)   REFERENCES books(book_id)
);

-- ---------- review_ratings ----------------------------------------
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

-- ---------- loans -------------------------------------------------
CREATE TABLE loans (
    loan_id           INTEGER       PRIMARY KEY,
    book_id           INTEGER,
    member_id         INTEGER,
    loan_date         DATE,
    due_date          DATE,
    return_date       DATE,

    -- ---- new columns ----
    "Fine Amount"     MONEY,           -- MONEY
    max_duration      INTERVAL,        -- INTERVAL
    "ReminderTime"    TIME,            -- TIME (without tz)

    FOREIGN KEY (book_id)   REFERENCES books(book_id),
    FOREIGN KEY (member_id) REFERENCES members(member_id)
);

-- ---------- view --------------------------------------------------
CREATE VIEW vw_book_rating_summary AS
SELECT b.book_id,
       COUNT(r.member_id) AS review_count,
       AVG(r.rating)      AS average_rating
FROM   books b
LEFT JOIN reviews r ON r.book_id = b.book_id
GROUP  BY b.book_id;
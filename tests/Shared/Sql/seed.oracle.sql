-- =============================================================
-- Seed data for the Oracle test fixture.
--
-- Oracle's schema is the connected user (SQLNATIVE), so the rows are
-- inserted once, without a schema prefix.
--
-- The text columns are NCLOB columns, so the values are converted
-- explicitly with TO_NCLOB: a plain string literal is sent by the
-- client as a character value, and the conversion to the national
-- character set would mangle it.
-- =============================================================

INSERT INTO books (book_id, title, author, publish_year, publisher, "Book Price", "book-edition", "BookAvailable", cover_image, "WEIGHT_KG", externalId, "Book Metadata", tags, language_code, "Summary XML")
VALUES
    (1, 'Clean Code', 'Robert C. Martin', 2008, 'Prentice Hall', 39.99, 1, 1, NULL, TO_BINARY_FLOAT(0.75), '11111111-1111-1111-1111-111111111111', TO_NCLOB('{"pages":464,"hardcover":true}'), TO_NCLOB('["clean-code","craft"]'), 'en', '<summary>Software craftsmanship.</summary>'),
    (2, 'The Pragmatic Programmer', 'Andrew Hunt', 1999, 'Addison-Wesley', 42.50, 2, 1, NULL, TO_BINARY_FLOAT(1.10), '22222222-2222-2222-2222-222222222222', TO_NCLOB('{"pages":352,"hardcover":false}'), TO_NCLOB('["craft","tooling"]'), 'en', '<summary>From journeyman to master.</summary>'),
    (3, 'Refactoring', 'Martin Fowler', 2018, 'Addison-Wesley', 54.00, 3, 0, NULL, TO_BINARY_FLOAT(1.25), '33333333-3333-3333-3333-333333333333', TO_NCLOB('{"pages":448,"hardcover":true}'), TO_NCLOB('["refactoring"]'), 'en', '<summary>Improving the design of existing code.</summary>');

INSERT INTO members (member_id, first_name, last_name, membership_date, status, "LoyaltyPoints", preferences, "last-login-ip", "Home Location")
VALUES
    (1, 'Ada', 'Lovelace', DATE '2020-01-15', 'active', 150, TO_NCLOB('{"language":"en"}'), '10.0.0.1', NULL),
    (2, 'Grace', 'Hopper', DATE '2021-06-01', 'active', 320, TO_NCLOB('{"language":"en"}'), '10.0.0.2', NULL),
    (3, 'Alan', 'Turing', DATE '2022-03-22', 'inactive', 40, TO_NCLOB('{"language":"fr"}'), '10.0.0.3', NULL),
    (4, 'Katherine', 'Johnson', DATE '2023-11-05', 'suspended', 0, TO_NCLOB('{}'), '10.0.0.4', NULL);

INSERT INTO reviews (member_id, book_id, rating, "COMMENT", created_at, "Updated At", "Helpful Flags")
VALUES
    (1, 1, 5, 'Excellent.',        TIMESTAMP '2023-01-01 10:00:00', TIMESTAMP '2023-02-01 10:00:00' AT TIME ZONE 'UTC', 7),
    (1, 2, 4, 'Very useful.',       TIMESTAMP '2023-01-02 11:30:00', TIMESTAMP '2023-02-02 11:30:00' AT TIME ZONE 'UTC', 3),
    (2, 1, 4, 'Good but long.',    TIMESTAMP '2023-01-03 09:15:00', TIMESTAMP '2023-02-03 09:15:00' AT TIME ZONE 'UTC', 5),
    (2, 3, 5, 'A classic.',         TIMESTAMP '2023-01-04 14:45:00', TIMESTAMP '2023-02-04 14:45:00' AT TIME ZONE 'UTC', 1),
    (3, 2, 3, 'Not for beginners.', TIMESTAMP '2023-01-05 16:20:00', TIMESTAMP '2023-02-05 16:20:00' AT TIME ZONE 'UTC', 2);

INSERT INTO review_ratings (review_member_id, review_book_id, rater_id, rating)
VALUES
    (1, 1, 2, 5),
    (1, 1, 3, 4),
    (1, 2, 3, 4),
    (2, 1, 3, 3),
    (2, 3, 4, 5);

INSERT INTO "external reviews" (source_id, source_type, rating, "COMMENT", created_at)
VALUES
    ('amazon-9780132350884', 'book', 5, TO_NCLOB('A classic.'),           TIMESTAMP '2023-06-01 10:00:00'),
    ('amazon-9780201616224', 'book', 4, TO_NCLOB('Very useful.'),         TIMESTAMP '2023-06-02 11:30:00'),
    ('goodreads-0132350882', 'book', 3, TO_NCLOB('Not for beginners.'),   TIMESTAMP '2023-06-03 09:15:00'),
    ('imdb-tt0111161',        'movie', 5, TO_NCLOB('A timeless classic.'), TIMESTAMP '2023-06-04 14:45:00'),
    ('imdb-tt0068646',        'movie', 4, TO_NCLOB('Watched it twice.'),   TIMESTAMP '2023-06-05 16:20:00');

INSERT INTO loans (loan_id, book_id, member_id, loan_date, due_date, return_date, "Fine Amount", max_duration, "ReminderTime")
VALUES
    (1, 1, 1, DATE '2024-01-01', DATE '2024-01-31', DATE '2024-01-28', 0.00, INTERVAL '30' DAY, INTERVAL '18' HOUR),
    (2, 2, 2, DATE '2024-01-10', DATE '2024-02-10', NULL,               2.50, INTERVAL '31' DAY, INTERVAL '19:30' HOUR TO MINUTE),
    (3, 3, 3, DATE '2024-02-01', DATE '2024-03-03', NULL,               0.00, INTERVAL '31' DAY, INTERVAL '12' HOUR);

-- =============================================================
-- Seed data for the PostgreSQL test fixture.
--
-- The same rows are inserted into the default schema and into the
-- "library" schema. The identifiers are kept small on purpose so
-- the test assertions stay readable.
-- =============================================================

-- ---------- default schema (public) -----------------------------

INSERT INTO books (book_id, title, author, publish_year, publisher, "Book Price", "book-edition", "BookAvailable", cover_image, "WEIGHT_KG", "externalId", "Book Metadata", tags, language_code, "Summary XML")
VALUES
    (1, 'Clean Code', 'Robert C. Martin', 2008, 'Prentice Hall', 39.99, 1, TRUE, NULL, 0.75, '11111111-1111-1111-1111-111111111111', '{"pages":464,"hardcover":true}', ARRAY['clean-code','craft'], 'en', '<summary>Software craftsmanship.</summary>'),
    (2, 'The Pragmatic Programmer', 'Andrew Hunt', 1999, 'Addison-Wesley', 42.50, 2, TRUE, NULL, 1.10, '22222222-2222-2222-2222-222222222222', '{"pages":352,"hardcover":false}', ARRAY['craft','tooling'], 'en', '<summary>From journeyman to master.</summary>'),
    (3, 'Refactoring', 'Martin Fowler', 2018, 'Addison-Wesley', 54.00, 3, FALSE, NULL, 1.25, '33333333-3333-3333-3333-333333333333', '{"pages":448,"hardcover":true}', ARRAY['refactoring'], 'en', '<summary>Improving the design of existing code.</summary>');

INSERT INTO members (member_id, first_name, last_name, membership_date, status, "LoyaltyPoints", preferences, "last-login-ip", "Home Location")
VALUES
    (1, 'Ada', 'Lovelace', '2020-01-15', 'active', 150, '{"language":"en"}', '10.0.0.1', NULL),
    (2, 'Grace', 'Hopper', '2021-06-01', 'active', 320, '{"language":"en"}', '10.0.0.2', NULL),
    (3, 'Alan', 'Turing', '2022-03-22', 'inactive', 40, '{"language":"fr"}', '10.0.0.3', NULL),
    (4, 'Katherine', 'Johnson', '2023-11-05', 'suspended', 0, '{}', '10.0.0.4', NULL);

INSERT INTO reviews (member_id, book_id, rating, comment, created_at, "Updated At", "Helpful Flags")
VALUES
    (1, 1, 5, 'Excellent.',        '2023-01-01 10:00:00', '2023-02-01 10:00:00', B'111'),
    (1, 2, 4, 'Very useful.',       '2023-01-02 11:30:00', '2023-02-02 11:30:00', B'011'),
    (2, 1, 4, 'Good but long.',    '2023-01-03 09:15:00', '2023-02-03 09:15:00', B'101'),
    (2, 3, 5, 'A classic.',         '2023-01-04 14:45:00', '2023-02-04 14:45:00', B'001'),
    (3, 2, 3, 'Not for beginners.', '2023-01-05 16:20:00', '2023-02-05 16:20:00', B'010');

INSERT INTO review_ratings (review_member_id, review_book_id, rater_id, rating)
VALUES
    (1, 1, 2, 5),
    (1, 1, 3, 4),
    (1, 2, 3, 4),
    (2, 1, 3, 3),
    (2, 3, 4, 5);

INSERT INTO "external reviews" (source_id, source_type, rating, comment, created_at)
VALUES
    ('amazon-9780132350884', 'book', 5, 'A classic.',                '2023-06-01 10:00:00'),
    ('amazon-9780201616224', 'book', 4, 'Very useful.',              '2023-06-02 11:30:00'),
    ('goodreads-0132350882', 'book', 3, 'Not for beginners.',        '2023-06-03 09:15:00'),
    ('imdb-tt0111161',        'movie', 5, 'A timeless classic.',      '2023-06-04 14:45:00'),
    ('imdb-tt0068646',        'movie', 4, 'Watched it twice.',        '2023-06-05 16:20:00');

INSERT INTO loans (loan_id, book_id, member_id, loan_date, due_date, return_date, "Fine Amount", max_duration, "ReminderTime")
VALUES
    (1, 1, 1, '2024-01-01', '2024-01-31', '2024-01-28', 0.00,  '30 00:00:00', '18:00:00'),
    (2, 2, 2, '2024-01-10', '2024-02-10', NULL,       2.50,  '31 00:00:00', '19:30:00'),
    (3, 3, 3, '2024-02-01', '2024-03-03', NULL,       0.00,  '31 00:00:00', '12:00:00');

-- ---------- library schema ---------------------------------------

INSERT INTO library.books (book_id, title, author, publish_year, publisher, "Book Price", "book-edition", "BookAvailable", cover_image, "WEIGHT_KG", "externalId", "Book Metadata", tags, language_code, "Summary XML")
VALUES
    (1, 'Clean Code', 'Robert C. Martin', 2008, 'Prentice Hall', 39.99, 1, TRUE, NULL, 0.75, '11111111-1111-1111-1111-111111111111', '{"pages":464,"hardcover":true}', ARRAY['clean-code','craft'], 'en', '<summary>Software craftsmanship.</summary>'),
    (2, 'The Pragmatic Programmer', 'Andrew Hunt', 1999, 'Addison-Wesley', 42.50, 2, TRUE, NULL, 1.10, '22222222-2222-2222-2222-222222222222', '{"pages":352,"hardcover":false}', ARRAY['craft','tooling'], 'en', '<summary>From journeyman to master.</summary>'),
    (3, 'Refactoring', 'Martin Fowler', 2018, 'Addison-Wesley', 54.00, 3, FALSE, NULL, 1.25, '33333333-3333-3333-3333-333333333333', '{"pages":448,"hardcover":true}', ARRAY['refactoring'], 'en', '<summary>Improving the design of existing code.</summary>');

INSERT INTO library.members (member_id, first_name, last_name, membership_date, status, "LoyaltyPoints", preferences, "last-login-ip", "Home Location")
VALUES
    (1, 'Ada', 'Lovelace', '2020-01-15', 'active', 150, '{"language":"en"}', '10.0.0.1', NULL),
    (2, 'Grace', 'Hopper', '2021-06-01', 'active', 320, '{"language":"en"}', '10.0.0.2', NULL),
    (3, 'Alan', 'Turing', '2022-03-22', 'inactive', 40, '{"language":"fr"}', '10.0.0.3', NULL),
    (4, 'Katherine', 'Johnson', '2023-11-05', 'suspended', 0, '{}', '10.0.0.4', NULL);

INSERT INTO library.reviews (member_id, book_id, rating, comment, created_at, "Updated At", "Helpful Flags")
VALUES
    (1, 1, 5, 'Excellent.',        '2023-01-01 10:00:00', '2023-02-01 10:00:00', B'111'),
    (1, 2, 4, 'Very useful.',       '2023-01-02 11:30:00', '2023-02-02 11:30:00', B'011'),
    (2, 1, 4, 'Good but long.',    '2023-01-03 09:15:00', '2023-02-03 09:15:00', B'101'),
    (2, 3, 5, 'A classic.',         '2023-01-04 14:45:00', '2023-02-04 14:45:00', B'001'),
    (3, 2, 3, 'Not for beginners.', '2023-01-05 16:20:00', '2023-02-05 16:20:00', B'010');

INSERT INTO library.review_ratings (review_member_id, review_book_id, rater_id, rating)
VALUES
    (1, 1, 2, 5),
    (1, 1, 3, 4),
    (1, 2, 3, 4),
    (2, 1, 3, 3),
    (2, 3, 4, 5);

INSERT INTO library."external reviews" (source_id, source_type, rating, comment, created_at)
VALUES
    ('amazon-9780132350884', 'book', 5, 'A classic.',                '2023-06-01 10:00:00'),
    ('amazon-9780201616224', 'book', 4, 'Very useful.',              '2023-06-02 11:30:00'),
    ('goodreads-0132350882', 'book', 3, 'Not for beginners.',        '2023-06-03 09:15:00'),
    ('imdb-tt0111161',        'movie', 5, 'A timeless classic.',      '2023-06-04 14:45:00'),
    ('imdb-tt0068646',        'movie', 4, 'Watched it twice.',        '2023-06-05 16:20:00');

INSERT INTO library.loans (loan_id, book_id, member_id, loan_date, due_date, return_date, "Fine Amount", max_duration, "ReminderTime")
VALUES
    (1, 1, 1, '2024-01-01', '2024-01-31', '2024-01-28', 0.00,  '30 00:00:00', '18:00:00'),
    (2, 2, 2, '2024-01-10', '2024-02-10', NULL,       2.50,  '31 00:00:00', '19:30:00'),
    (3, 3, 3, '2024-02-01', '2024-03-03', NULL,       0.00,  '31 00:00:00', '12:00:00');

-- ---------- sequences ---------------------------------------------
-- The seed rows carry explicit keys, so the sequences are moved past
-- them; otherwise the next insert would collide with a seeded row.

SELECT setval(pg_get_serial_sequence('books', 'book_id'), (SELECT MAX(book_id) FROM books));
SELECT setval(pg_get_serial_sequence('members', 'member_id'), (SELECT MAX(member_id) FROM members));
SELECT setval(pg_get_serial_sequence('loans', 'loan_id'), (SELECT MAX(loan_id) FROM loans));

SELECT setval(pg_get_serial_sequence('library.books', 'book_id'), (SELECT MAX(book_id) FROM library.books));
SELECT setval(pg_get_serial_sequence('library.members', 'member_id'), (SELECT MAX(member_id) FROM library.members));
SELECT setval(pg_get_serial_sequence('library.loans', 'loan_id'), (SELECT MAX(loan_id) FROM library.loans));

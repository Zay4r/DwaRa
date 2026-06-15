-- ============================================================
-- MessengerLogger — SQL seed / test data
-- Run these against messenger.db with any SQLite client
-- e.g.  sqlite3 messenger.db < seed.sql
--       or paste into DB Browser for SQLite
-- ============================================================

-- ── 1. Customers ─────────────────────────────────────────────

INSERT INTO Customers (FacebookPsid, CreatedAt) VALUES
  ('1111111111111111', '2024-06-01 08:00:00'),
  ('2222222222222222', '2024-06-02 09:30:00'),
  ('3333333333333333', '2024-06-03 14:15:00');

-- ── 2. Messages — Customer 1 conversation ───────────────────
--    SenderRole is stored as text: 'Customer' or 'Admin'

INSERT INTO Messages (CustomerId, FacebookMid, SenderRole, MessageText, AttachmentUrl, SentAt) VALUES
  (1, 'm_aaa001', 'Customer', 'Hello, I want to order a cake.',        NULL,                                          '2024-06-01 08:01:00'),
  (1, 'm_aaa002', 'Admin',    'Hi! What size and flavor would you like?', NULL,                                        '2024-06-01 08:03:00'),
  (1, 'm_aaa003', 'Customer', 'Chocolate, 1kg please.',                NULL,                                          '2024-06-01 08:05:00'),
  (1, 'm_aaa004', 'Admin',    'Perfect. Total is 25,000 Ks. Please send payment proof.', NULL,                        '2024-06-01 08:07:00'),
  (1, 'm_aaa005', 'Customer', NULL, 'https://cdn.fbsbx.com/payment_proof_001.jpg',                                    '2024-06-01 08:10:00'),
  (1, 'm_aaa006', 'Admin',    'Payment received! Your order is confirmed. Delivery tomorrow.', NULL,                  '2024-06-01 08:12:00');

-- ── 3. Messages — Customer 2 conversation ───────────────────

INSERT INTO Messages (CustomerId, FacebookMid, SenderRole, MessageText, AttachmentUrl, SentAt) VALUES
  (2, 'm_bbb001', 'Customer', 'Do you have birthday cakes available?',  NULL,                                         '2024-06-02 09:31:00'),
  (2, 'm_bbb002', 'Admin',    'Yes! We have custom birthday cakes. Check our menu:', NULL,                            '2024-06-02 09:33:00'),
  (2, 'm_bbb003', 'Admin',    NULL, 'https://cdn.fbsbx.com/menu_birthday_cakes.jpg',                                  '2024-06-02 09:33:30'),
  (2, 'm_bbb004', 'Customer', 'I like the strawberry one. How much?',   NULL,                                         '2024-06-02 09:35:00'),
  (2, 'm_bbb005', 'Admin',    'Strawberry 0.5kg = 18,000 Ks, 1kg = 30,000 Ks.', NULL,                               '2024-06-02 09:36:00');

-- ── 4. Messages — Customer 3 (one message, no reply yet) ────

INSERT INTO Messages (CustomerId, FacebookMid, SenderRole, MessageText, AttachmentUrl, SentAt) VALUES
  (3, 'm_ccc001', 'Customer', 'What are your opening hours?', NULL, '2024-06-03 14:16:00');


-- ============================================================
-- Useful SELECT queries for verification
-- ============================================================

-- All customers with message counts
SELECT
    c.Id,
    c.FacebookPsid,
    c.CreatedAt,
    COUNT(m.Id)          AS TotalMessages,
    MAX(m.SentAt)        AS LastMessageAt
FROM Customers c
LEFT JOIN Messages m ON m.CustomerId = c.Id
GROUP BY c.Id
ORDER BY c.CreatedAt;

-- Full conversation for customer 1 (chronological)
SELECT
    m.Id,
    m.SenderRole,
    m.MessageText,
    m.AttachmentUrl,
    m.SentAt,
    m.FacebookMid
FROM Messages m
WHERE m.CustomerId = 1
ORDER BY m.SentAt;

-- All messages newest-first
SELECT
    m.Id,
    c.FacebookPsid,
    m.SenderRole,
    m.MessageText,
    m.AttachmentUrl,
    m.SentAt
FROM Messages m
JOIN Customers c ON c.Id = m.CustomerId
ORDER BY m.SentAt DESC;

-- Only customer messages (inbound)
SELECT * FROM Messages WHERE SenderRole = 'Customer' ORDER BY SentAt;

-- Only admin messages (outbound)
SELECT * FROM Messages WHERE SenderRole = 'Admin' ORDER BY SentAt;

-- Messages with attachments only
SELECT * FROM Messages WHERE AttachmentUrl IS NOT NULL ORDER BY SentAt;

-- Lookup by Facebook mid
SELECT * FROM Messages WHERE FacebookMid = 'm_aaa005';

-- Stats summary
SELECT
    (SELECT COUNT(*) FROM Customers)                        AS TotalCustomers,
    (SELECT COUNT(*) FROM Messages)                         AS TotalMessages,
    (SELECT COUNT(*) FROM Messages WHERE SenderRole = 'Customer') AS CustomerMessages,
    (SELECT COUNT(*) FROM Messages WHERE SenderRole = 'Admin')    AS AdminMessages,
    (SELECT MIN(SentAt) FROM Messages)                      AS FirstMessage,
    (SELECT MAX(SentAt) FROM Messages)                      AS LastMessage;

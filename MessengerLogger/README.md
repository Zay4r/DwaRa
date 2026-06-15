# MessengerLogger

.NET 8 Web API — Facebook Messenger webhook logger with SQLite storage.

## Quick start

```bash
cd D:\Zay4r\DwaRa\MessengerLogger
dotnet restore
dotnet run
```

Database (`messenger.db`) is created automatically on first run via `db.Database.Migrate()`.

To seed test data:
```bash
sqlite3 messenger.db < seed.sql
```

---

## Configuration — appsettings.json

```json
{
  "Facebook": {
    "VerifyToken": "your_verify_token",
    "AppSecret":   "your_app_secret",
    "PageId":      "your_page_id"
  },
  "ConnectionStrings": {
    "Default": "Data Source=messenger.db"
  }
}
```

---

## Webhook endpoints (Facebook)

| Method | Path       | Purpose                        |
|--------|------------|--------------------------------|
| GET    | /webhook   | Facebook verification handshake |
| POST   | /webhook   | Receive message events          |

---

## Read API endpoints

### Customers

| Method | Path                              | Description                              |
|--------|-----------------------------------|------------------------------------------|
| GET    | /api/customers                    | List all customers (paged)               |
| GET    | /api/customers/{id}               | Customer detail + all their messages     |
| GET    | /api/customers/{id}/conversation  | Clean chronological chat thread          |

**Query params for `/api/customers`:**
- `page` (default: 1)
- `pageSize` (default: 20, max: 100)

**Query params for `/api/customers/{id}/conversation`:**
- `from` — ISO datetime, e.g. `2024-06-01T00:00:00`
- `to`   — ISO datetime

---

### Messages

| Method | Path                     | Description                        |
|--------|--------------------------|------------------------------------|
| GET    | /api/messages            | All messages (paged, filterable)   |
| GET    | /api/messages/{id}       | Single message by DB id            |
| GET    | /api/messages/mid/{mid}  | Single message by Facebook mid     |

**Query params for `/api/messages`:**
- `page`, `pageSize` (default: 1 / 50, max pageSize: 200)
- `role` — `Customer` or `Admin`
- `customerId` — filter to one customer
- `from`, `to` — date range

---

### Stats

| Method | Path        | Description          |
|--------|-------------|----------------------|
| GET    | /api/stats  | Aggregate counts     |

**Response:**
```json
{
  "totalCustomers": 3,
  "totalMessages": 12,
  "customerMessages": 7,
  "adminMessages": 5,
  "firstMessageAt": "2024-06-01T08:01:00Z",
  "lastMessageAt": "2024-06-03T14:16:00Z"
}
```

---

## Example requests

```bash
# List customers (page 1)
GET /api/customers

# Get conversation for customer id=1
GET /api/customers/1/conversation

# Get conversation filtered by date
GET /api/customers/1/conversation?from=2024-06-01&to=2024-06-30

# All customer (inbound) messages
GET /api/messages?role=Customer

# Messages for one customer, newest first
GET /api/messages?customerId=1

# Look up by Facebook message id
GET /api/messages/mid/m_aaa005

# Stats
GET /api/stats
```

---

## Testing with ngrok (Facebook webhook)

```bash
ngrok http 5000
# Copy the https URL → paste into Facebook App > Webhooks > Callback URL
# Verify token must match Facebook:VerifyToken in appsettings.json
```

## DB Browser for SQLite

Download from https://sqlitebrowser.org — open `messenger.db` directly to inspect tables.

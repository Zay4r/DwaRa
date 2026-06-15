namespace MessengerLogger.DTOs;

// ── Customer summaries ──────────────────────────────────────────────────────

public record CustomerSummaryDto(
    int Id,
    string FacebookPsid,
    DateTime CreatedAt,
    int TotalMessages,
    DateTime? LastMessageAt
);

public record CustomerDetailDto(
    int Id,
    string FacebookPsid,
    DateTime CreatedAt,
    IEnumerable<MessageDto> Messages
);

// ── Message ─────────────────────────────────────────────────────────────────

public record MessageDto(
    int Id,
    string FacebookMid,
    string SenderRole,       // "Customer" | "Admin"
    string? MessageText,
    string? AttachmentUrl,
    DateTime SentAt
);

// ── Conversation thread ─────────────────────────────────────────────────────

public record ConversationDto(
    int CustomerId,
    string FacebookPsid,
    IEnumerable<MessageDto> Messages
);

// ── Paged result wrapper ────────────────────────────────────────────────────

public record PagedResult<T>(
    IEnumerable<T> Items,
    int TotalCount,
    int Page,
    int PageSize
);

// ── Stats ───────────────────────────────────────────────────────────────────

public record StatsDto(
    int TotalCustomers,
    int TotalMessages,
    int CustomerMessages,
    int AdminMessages,
    DateTime? FirstMessageAt,
    DateTime? LastMessageAt
);

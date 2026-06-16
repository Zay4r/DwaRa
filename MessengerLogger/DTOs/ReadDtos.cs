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
    string? ReplyToMid,
    bool IsPaymentImage,
    DateTime? PaymentMarkedAt,
    DateTime SentAt
);

public record OrderDto(
    int Id,
    int CustomerId,
    string ConfirmationType,
    int? SourceMessageId,
    int? ConfirmationMessageId,
    string? RecipientName,
    string? PhoneNumber,
    string? AddressLine,
    string? Product_1,
    string? Product_2,
    string? Product_3,
    string? Product_4,
    string? Product_5,
    string? Product_6,
    string? Product_7,
    string? Product_8,
    string? Product_9,
    string? Product_10,
    string? Total,
    string? Remark,
    string? PaymentImageUrl,
    string RawCustomerInfo,
    DateTime ConfirmedAt,
    DateTime CreatedAt
);

public record ReceiptDto(
    int OrderId,
    string RelativeUrl,
    string PublicUrl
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

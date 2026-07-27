namespace InterDataSoft.Domain.Entities;

public enum TicketStatus
{
    New = 1,
    InProgress = 2,
    WaitingClient = 3,
    Resolved = 4,
    Closed = 5
}

public enum TicketPriority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}
namespace ClockRight.Models;

public enum RequestStatus
{
    Pending,
    Approved,
    Denied,
    Cancelled
}

public enum SwapStatus
{
    Open,        // posted by the employee, waiting for a coworker
    Accepted,    // a qualified coworker accepted, waiting for manager
    Approved,    // manager approved – assignment moves to the new employee
    Rejected,    // manager rejected
    Cancelled    // employee withdrew it
}

public enum PayPeriodStatus
{
    Open,
    Processed
}

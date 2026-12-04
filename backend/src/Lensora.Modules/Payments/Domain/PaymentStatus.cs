namespace Lensora.Modules.Payments.Domain;

public enum PaymentStatus
{
    Initiated = 0,
    Successful = 1,
    Failed = 2,
    Refunded = 3
}

public enum PaymentGatewayType
{
    Paystack = 0,
    Simulated = 1
}

public enum LedgerAccount
{
    ClientEscrow = 0,
    PlatformCommission = 1,
    StudioPayable = 2
}

public enum LedgerEntryDirection
{
    Debit = 0,
    Credit = 1
}

public enum PaymentPurpose
{
    Deposit = 0,
    Balance = 1
}

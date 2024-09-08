namespace OpenEnd.Domain.Exceptions;
public class NoVendorTxnIdException : Exception
{
    public NoVendorTxnIdException(Exception? ex = null) : base("No Vendor Txn Id has been provided", ex)
    {
    }
}

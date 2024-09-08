namespace OpenEnd.Domain.Exceptions;
public class InvalidTransactionException: Exception
{
    public InvalidTransactionException(Guid TxnId, Exception? ex = null) : base("Transaction with this TxnId does not exist. TxnId: " + TxnId, ex)
    {
    }
}

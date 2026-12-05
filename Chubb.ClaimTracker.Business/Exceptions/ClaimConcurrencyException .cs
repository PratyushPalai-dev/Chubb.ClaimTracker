namespace Chubb.ClaimTracker.Business.Exceptions
{
    public class ClaimConcurrencyException : Exception
    {
        public ClaimConcurrencyException(string message)
            : base(message)
        {
        }

        public ClaimConcurrencyException(
            string message,
            Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
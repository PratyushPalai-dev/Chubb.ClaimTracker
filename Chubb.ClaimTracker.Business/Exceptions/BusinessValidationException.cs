namespace Chubb.ClaimTracker.Business.Exceptions
{
    public class BusinessValidationException : Exception
    {
        public BusinessValidationException(string message)
            : base(message)
        {
        }
    }
}
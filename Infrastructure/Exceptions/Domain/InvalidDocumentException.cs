namespace Payments.Infrastructure.Exceptions.Domain
{
    public class InvalidDocumentException : DomainException
    {
        public InvalidDocumentException() : base("The document is invalid.")
        {
        }
    }
}

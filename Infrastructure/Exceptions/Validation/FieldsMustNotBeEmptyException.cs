namespace Payments.Infrastructure.Exceptions.Validation
{
    public class FieldsMustNotBeEmptyException : Exception
    {
        public FieldsMustNotBeEmptyException() : base("The fields cannot be empty") { }
    }
}

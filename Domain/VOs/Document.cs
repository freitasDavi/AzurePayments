using Payments.Infrastructure.Exceptions.Domain;
using System.Text.RegularExpressions;

namespace Payments.Domain.VOs
{
    public sealed class Document
    {
        public string Value { get; }

        private Document(string value)
        {
            Value = value;
        }

        public static Document Create (string value)
        {
            if (!Regex.IsMatch(value, "([0-9]{2}[\\.]?[0-9]{3}[\\.]?[0-9]{3}[\\/]?[0-9]{4}[-]?[0-9]{2})|([0-9]{3}[\\.]?[0-9]{3}[\\.]?[0-9]{3}[-]?[0-9]{2})"))
                throw new InvalidDocumentException();

            return new Document(value);
        }
    }
}
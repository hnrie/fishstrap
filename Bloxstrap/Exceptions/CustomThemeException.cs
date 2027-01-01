namespace Bloxstrap.Exceptions
{
    internal class CustomThemeException : Exception
    {
        public CustomThemeException(string message, Exception? innerException = null)
            : base(message, innerException) { }
    }
}

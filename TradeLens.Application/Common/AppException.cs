namespace TradeLens.Application
{
    // An expected error with an HTTP status, for example "wrong password" (401)
    public class AppException : Exception
    {
        public int StatusCode { get; }

        public AppException(string message, int statusCode = 400) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
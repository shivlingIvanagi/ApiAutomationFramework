namespace ApiAutomationFramework.Core.Http
{
    using System;
    using System.Net.Http;

    public class ApiException : Exception
    {
        public HttpResponseMessage Response { get; }

        public ApiException(string message, Exception innerException, HttpResponseMessage response)
            : base(message, innerException)
        {
            Response = response;
        }
    }
}
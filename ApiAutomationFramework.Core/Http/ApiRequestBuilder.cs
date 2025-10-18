namespace ApiAutomationFramework.Core.Http
{
    using System.Net.Http;

    public class ApiRequestBuilder
    {
        private readonly ApiRequest _request = new ApiRequest();

        public static ApiRequestBuilder Create() => new ApiRequestBuilder();

        public ApiRequestBuilder WithMethod(HttpMethod method)
        {
            _request.Method = method;
            return this;
        }

        public ApiRequestBuilder Get() => WithMethod(HttpMethod.Get);

        public ApiRequestBuilder Post() => WithMethod(HttpMethod.Post);

        public ApiRequestBuilder Put() => WithMethod(HttpMethod.Put);

        public ApiRequestBuilder Delete() => WithMethod(HttpMethod.Delete);

        public ApiRequestBuilder Patch() => WithMethod(new HttpMethod("PATCH"));

        public ApiRequestBuilder WithEndpoint(string endpoint)
        {
            _request.Endpoint = endpoint;
            return this;
        }

        public ApiRequestBuilder WithHeader(string key, string value)
        {
            _request.Headers[key] = value;
            return this;
        }

        public ApiRequestBuilder WithQueryParam(string key, string value)
        {
            _request.QueryParams[key] = value;
            return this;
        }

        public ApiRequestBuilder WithBody(object body)
        {
            _request.Body = body;
            return this;
        }

        public ApiRequest Build() => _request;
    }
}

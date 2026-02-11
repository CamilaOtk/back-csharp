namespace Example.Domain.Entities.AWS.Lambda
{
    public class Invoike
    {
        public class Response
        {
            public Response(bool success, string message, dynamic data)
            {
                Success = success;
                Message = message;
                Data = data;
            }

            public bool Success { get; set; }
            public string Message { get; set; }
            public dynamic Data { get; set; }
        }
    }
}

using Amazon.Lambda;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using System;
using System.Text;
using System.Threading.Tasks;

namespace Example.Infrastruture.Data.Lambdas
{
    public class InvokeLambda
    {
        private string NameFunction { get; set; }
        private InvocationType InvocationType { get; set; }

        private readonly AmazonLambdaClient lambdaClient;

        public InvokeLambda(string nameFunction, InvocationType invocationType)
        {
            
        }

        public async Task<Domain.Entities.AWS.Lambda.Invoike.Response> APIGateway(string payloadRequest, int successStatusCode)
        {
            try
            {
                APIGatewayProxyRequest aPIGatewayProxyRequest = new APIGatewayProxyRequest();

                aPIGatewayProxyRequest.Body = payloadRequest;

                InvokeRequest invokeRequest = new InvokeRequest()
                {
                    FunctionName = NameFunction,
                    InvocationType = InvocationType,
                    Payload = JsonConvert.SerializeObject(aPIGatewayProxyRequest)
                };

                var result = await lambdaClient.InvokeAsync(invokeRequest);
                var jsonResult = Encoding.ASCII.GetString(result.Payload.ToArray());

                if (result.StatusCode == successStatusCode)
                    return new Domain.Entities.AWS.Lambda.Invoike.Response(true, "Request success!", JsonConvert.DeserializeObject(jsonResult));
                else
                    return new Domain.Entities.AWS.Lambda.Invoike.Response(false, "Request error!", JsonConvert.DeserializeObject(jsonResult));
            }
            catch (Exception e)
            {
                return new Domain.Entities.AWS.Lambda.Invoike.Response(false, "Error process request!", e);
            }
        }
    }
}

using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using Example.Infrastructure.Helper.Email.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Example.Infrastructure.Helper.Email.DynamoDB
{
    public class RetrieveAccountRepository
    {
        private readonly AmazonDynamoDBClient _client;
        private readonly DynamoDBContext _context;
        public RetrieveAccountRepository(string accessKey, string secretKey)
        {
            _client = new AmazonDynamoDBClient(accessKey, secretKey, RegionEndpoint.USEast1);
            _context = new DynamoDBContext(_client);
        }

        public async Task AddRequest(UserRetrieveAccount model)
        {
            await _context.SaveAsync(model);
        }

        public async Task DeleteRequest(UserRetrieveAccount model)
        {
            await _context.DeleteAsync(model);
        }

        public IEnumerable<UserRetrieveAccount> GetByOriginId(int originid)
        {
            QueryFilter filter = new QueryFilter("OriginId", QueryOperator.Equal, originid);

            QueryOperationConfig config = new QueryOperationConfig()
            {
                Filter = filter,

            };

            var table = _context.GetTargetTable<UserRetrieveAccount>();

            Search search = table.Query(config);

            List<Document> data = search.GetNextSetAsync().GetAwaiter().GetResult();

            IEnumerable<UserRetrieveAccount> merchants = _context.FromDocuments<UserRetrieveAccount>(data);
            return merchants;
        }

        public IEnumerable<UserRetrieveAccount> GetByKey(string key)
        {
            var table = _context.GetTargetTable<UserRetrieveAccount>();
            var scanOps = new ScanOperationConfig();

            var results = table.Scan(scanOps);
            List<Document> data = results.GetNextSetAsync().GetAwaiter().GetResult();

            IEnumerable<UserRetrieveAccount> UserRetrieveAccount = _context.FromDocuments<UserRetrieveAccount>(data);

            return UserRetrieveAccount.ToList().Where(c => c.Key == key);
        }
    }
}

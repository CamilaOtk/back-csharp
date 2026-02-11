using System.Data;
using System.Threading.Tasks;

namespace Example.Infrastructure.Helper.Interfaces.Helper
{
    public interface IConnectionFactory
    {
        Task<IDbConnection> OpenConnectionAsync();
        IDbConnection OpenConnection();
    }
}

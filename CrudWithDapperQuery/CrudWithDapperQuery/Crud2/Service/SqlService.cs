using Crud2.Service.IService;
using Npgsql;

namespace Crud2.Service
{
    public class SqlService : ISqlService
    {

        private String mConfiguration;

        public SqlService(IConfiguration configuration) {
            mConfiguration = configuration["ConnectionStrings:DbConnection"];
        }

        public NpgsqlConnection  GetNpgsqlConnection()
        {
            return new NpgsqlConnection(mConfiguration);
        }
    }
}

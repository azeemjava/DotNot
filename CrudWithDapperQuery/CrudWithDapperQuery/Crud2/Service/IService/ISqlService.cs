using Npgsql;

namespace Crud2.Service.IService
{
    public interface ISqlService
    {

        NpgsqlConnection GetNpgsqlConnection(); 
    }
}

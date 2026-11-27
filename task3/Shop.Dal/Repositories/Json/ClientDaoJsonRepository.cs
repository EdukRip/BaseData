using Shop.Dal.Daos;

namespace Shop.Dal.Repositories.Json;

public class ClientDaoJsonRepository : BaseJsonRepository<ClientDao>
{
    public ClientDaoJsonRepository() : base("clients.json") { }
}
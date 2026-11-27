using Shop.Dal.Daos;

namespace Shop.Dal.Repositories.Json;

public class GoodDaoJsonRepository : BaseJsonRepository<GoodDao>
{
    public GoodDaoJsonRepository() : base("goods.json") { }
}
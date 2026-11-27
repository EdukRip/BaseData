using Shop.Dal.Daos;

namespace Shop.Dal.Repositories.Json;

public class ShopDaoJsonRepository : BaseJsonRepository<ShopDao>
{
    public ShopDaoJsonRepository() : base("shops.json") { }
}
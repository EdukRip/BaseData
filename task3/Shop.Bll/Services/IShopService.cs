using Shop.Bll; 

namespace Shop.Bll.Services;

public interface IShopService
{
    IEnumerable<ShopBlo> GetAll();
    ShopBlo? GetById(int id);
    ShopBlo Add(ShopBlo shop);
    bool Update(ShopBlo shop);
    bool Delete(int id);
}
using Core;
using Shop.Dal.Daos;
using Shop.Bll;

namespace Shop.Bll.Services;

public class ShopService : IShopService
{
    private readonly IRepository<ShopDao> _repository;

    public ShopService(IRepository<ShopDao> repository)
    {
        _repository = repository;
    }

    public IEnumerable<ShopBlo> GetAll() =>
        _repository.ReadAll().Select(dao => new ShopBlo(dao.Id, dao.Name, dao.Code));

    public ShopBlo? GetById(int id)
    {
        var dao = _repository.Read(id);
        return dao is null ? null : new ShopBlo(dao.Id, dao.Name, dao.Code);
    }

    public ShopBlo Add(ShopBlo shop)
    {
        var dao = new ShopDao(0, shop.Name, shop.Code); 
        var createdDao = _repository.Create(dao);
        return new ShopBlo(createdDao.Id, createdDao.Name, createdDao.Code);
    }

    public bool Update(ShopBlo shop)
    {
        var dao = new ShopDao(shop.Id, shop.Name, shop.Code);
        return _repository.Update(dao);
    }

    public bool Delete(int id) => _repository.Delete(id);
}
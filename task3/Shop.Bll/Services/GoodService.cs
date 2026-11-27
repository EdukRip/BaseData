using Core;
using Shop.Dal.Daos;
using Shop.Bll;

namespace Shop.Bll.Services;

public class GoodService : IGoodService
{
    private readonly IRepository<GoodDao> _repository;

    public GoodService(IRepository<GoodDao> repository)
    {
        _repository = repository;
    }

    public IEnumerable<GoodBlo> GetAll() =>
        _repository.ReadAll().Select(dao => new GoodBlo(dao.Id, dao.Name, dao.Code));

    public GoodBlo? GetById(int id)
    {
        var dao = _repository.Read(id);
        return dao is null ? null : new GoodBlo(dao.Id, dao.Name, dao.Code);
    }

    public GoodBlo Add(GoodBlo good)
    {
        var dao = new GoodDao(0, good.Name, good.Code);
        var createdDao = _repository.Create(dao);
        return new GoodBlo(createdDao.Id, createdDao.Name, createdDao.Code);
    }

    public bool Update(GoodBlo good)
    {
        var dao = new GoodDao(good.Id, good.Name, good.Code);
        return _repository.Update(dao);
    }

    public bool Delete(int id) => _repository.Delete(id);
}
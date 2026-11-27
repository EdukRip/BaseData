using Core;
using Shop.Dal.Daos;
using Shop.Bll;

namespace Shop.Bll.Services;

public class ClientService : IClientService
{
    private readonly IRepository<ClientDao> _repository;

    public ClientService(IRepository<ClientDao> repository)
    {
        _repository = repository;
    }

    public IEnumerable<ClientBlo> GetAll() =>
        _repository.ReadAll().Select(dao => 
            new ClientBlo(dao.Id, dao.Name, dao.LastName, dao.Patronymic, dao.Birthday));

    public ClientBlo? GetById(int id)
    {
        var dao = _repository.Read(id);
        return dao is null ? null : new ClientBlo(dao.Id, dao.Name, dao.LastName, dao.Patronymic, dao.Birthday);
    }

    public ClientBlo Add(ClientBlo client)
    {
        var dao = new ClientDao(0, client.FirstName, client.LastName, client.Patronymic, client.Birthday);
        var createdDao = _repository.Create(dao);
        return new ClientBlo(createdDao.Id, createdDao.Name, createdDao.LastName, createdDao.Patronymic, createdDao.Birthday);
    }

    public bool Update(ClientBlo client)
    {
        var dao = new ClientDao(client.Id, client.FirstName, client.LastName, client.Patronymic, client.Birthday);
        return _repository.Update(dao);
    }

    public bool Delete(int id) => _repository.Delete(id);
}
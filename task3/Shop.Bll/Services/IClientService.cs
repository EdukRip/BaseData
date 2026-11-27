namespace Shop.Bll.Services;

public interface IClientService
{
    IEnumerable<ClientBlo> GetAll();
    ClientBlo? GetById(int id);
    ClientBlo Add(ClientBlo client);
    bool Update(ClientBlo client);
    bool Delete(int id);
}
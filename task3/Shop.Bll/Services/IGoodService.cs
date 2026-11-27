namespace Shop.Bll.Services;

public interface IGoodService
{
    IEnumerable<GoodBlo> GetAll();
    GoodBlo? GetById(int id);
    GoodBlo Add(GoodBlo good);
    bool Update(GoodBlo good);
    bool Delete(int id);
}
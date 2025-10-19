using Ciberinfrastructura_web.Models;

namespace Ciberinfrastructura_web.DataAccess
{
    public interface IDataAccessProvider
    {
        CatPersonal GetPersonal(int id);
        List<CatPersonal> GetPersonals();
        CatPersonal PostPersonal(CatPersonal personal);


    }
}

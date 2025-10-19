using Ciberinfrastructura_web.Models;

namespace Ciberinfrastructura_web.DataAccess
{
    public class DataAccessProvider : IDataAccessProvider
    {
        private readonly PostgreSqlContext _context;

        public DataAccessProvider(PostgreSqlContext context)
        {
            _context = context;
        }

        CatPersonal IDataAccessProvider.GetPersonal(int id)
        {
            return _context.catpersonales.FirstOrDefault(predicate: p => p.id == id);
        }

        List<CatPersonal> IDataAccessProvider.GetPersonals()
        {
            return _context.catpersonales.ToList();
        }

        CatPersonal IDataAccessProvider.PostPersonal(CatPersonal personal)
        {
            _context.catpersonales.Add(personal);
            _context.SaveChanges();
            return personal;
        }
    }
}

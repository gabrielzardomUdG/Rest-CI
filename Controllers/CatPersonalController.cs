using Ciberinfrastructura_web.DataAccess;
using Ciberinfrastructura_web.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace Ciberinfrastructura_web.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class CatPersonalController : ControllerBase
    {
        private readonly IDataAccessProvider _dataAccessProvider;
        public CatPersonalController(IDataAccessProvider dataAccessProvider)
        {
            _dataAccessProvider = dataAccessProvider;
        }

        [HttpGet]
        public IEnumerable<CatPersonal>Get()
        {
            return _dataAccessProvider.GetPersonals();
        }


        [HttpGet("{id}")]
        public CatPersonal GetID(int id)
        {
            return _dataAccessProvider.GetPersonal(id);
        }

        [HttpPost]
        public ActionResult<CatPersonal> Post([FromBody] CatPersonal personal)
        {
            return StatusCode(201,_dataAccessProvider.PostPersonal(personal));
        }

    }
}

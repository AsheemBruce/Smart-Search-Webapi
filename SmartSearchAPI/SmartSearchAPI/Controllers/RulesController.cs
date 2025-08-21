using Librarys.Dtos;
using Librarys.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartSearchAPI.Domains;
using System.Data;

namespace SmartSearchAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RulesController : ControllerBase
    {
        private readonly SmartSearchDbcontext dbcontext;

        public RulesController(SmartSearchDbcontext dbcontext)
        {
          
            this.dbcontext = dbcontext;
        }

        [HttpGet]
        public async Task<ActionResult<Rules>> GetRule()
        {

            var result = await dbcontext.rules.ToListAsync();
            return Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult<Rules>> CreateRule(RuleResponseDto model)
        {
            var result = new Rules()
            {
                
                EmpireId = model.EmpireId,
                Name = model.Name,
                Description = model.Description,
                satus = model.satus,
                Capability = model.Capability,
                Portfolio = model.Portfolio,
            };
            dbcontext.Add(result);
            await dbcontext.SaveChangesAsync();
            return Ok();
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Rule>> GetByiD(int id)
        {
            var result = await dbcontext.rules.FirstOrDefaultAsync(x => x.Id == id);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Rule>> UpdateRule(int id, [FromBody] RuleResponseDto model)
        {
            var result = await dbcontext.rules.FirstOrDefaultAsync(p => p.Id == id);
            if (result == null)
            {
                return NotFound();

            }
            else
            {
                result.EmpireId = model.EmpireId;
                result.Portfolio = model.Portfolio;
                result.satus = model.satus;
                result.Capability = model.Capability;
                result.Name = model.Name;
                result.Description = model.Description;

                await dbcontext.SaveChangesAsync();
                return Ok(result);
            }

        }
        [HttpDelete]
        public async Task<ActionResult<Rule>> DeleteRule(int id)
        {
            var Result = await dbcontext.rules.FirstOrDefaultAsync(p => p.Id == id);
            if (Result == null)
            {
                return NotFound();
            }
            else
            {
                dbcontext.rules.Remove(Result);
                dbcontext.SaveChangesAsync();
                return Ok(Result);
            }


        }

    }
}

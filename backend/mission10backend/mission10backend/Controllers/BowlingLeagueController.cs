using mission10backend.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace mission10backend.Controllers

{
    [Route("api/[controller]")]
    [ApiController]
    public class BowlingLeagueController : ControllerBase
    {
        private BowlingLeagueContext _context;

        public BowlingLeagueController(BowlingLeagueContext temp)
        {   
            _context = temp;
        }

// GET: api/BowlingLeague
        [HttpGet(Name = "GetBowlers")]
        public IEnumerable<object> Get()
        {
            var bowlers = _context.Bowlers
                .Join(_context.Teams,
                    b => b.TeamId,
                    t => t.TeamId,
                    (b, t) => new { b, t })
                .Where(bt => bt.t.TeamName == "Marlins" || bt.t.TeamName == "Sharks")
                .Select(bt => new
                {
                    bt.b.BowlerId,
                    bt.b.BowlerFirstName,
                    bt.b.BowlerLastName,
                    bt.b.BowlerMiddleInit,
                    bt.b.BowlerAddress,
                    bt.b.BowlerCity,
                    bt.b.BowlerState,
                    bt.b.BowlerZip,
                    bt.b.BowlerPhoneNumber,
                    bt.t.TeamName
                })
                .ToList();

            return bowlers;
        }
    
    }
}
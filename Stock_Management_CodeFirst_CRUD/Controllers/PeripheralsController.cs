using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stock_Management_CodeFirst_CRUD.Models;
using Stock_Management_CodeFirst_CRUD.Repositories;

namespace Stock_Management_CodeFirst_CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeripheralsController : ControllerBase
    {
        private readonly IPeripheralRepository _repo;

        public PeripheralsController(IPeripheralRepository repo)
        {
            _repo = repo;
        }

        // GET: api/Peripherals
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Peripheral>>> GetPeripherals()
        {
            var peripherals =await _repo.GetAll();
            return Ok(peripherals);
        }

        // GET: api/Peripherals/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Peripheral>> GetPeripheral(int id)
        {
            var peripheral = await _repo.GetById(id);

            if (peripheral == null)
            {
                return NotFound();
            }

            return Ok(peripheral);
        }

        // PUT: api/Peripherals/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPeripheral(int id,Peripheral peripheral)
        {
            try
            {
                if (peripheral.Id != id)
                {
                    return BadRequest();
                }
                await _repo.Update(peripheral);
                return Ok(peripheral);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        // POST: api/Peripherals
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Peripheral>> PostPeripheral(Peripheral peripheral)
        {
            await _repo.Add(peripheral);
            return CreatedAtAction("GetPeripheral", new { id = peripheral.Id }, peripheral);
        }

        // DELETE: api/Peripherals/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePeripheral(int id)
        {
            var peripheral = await _repo.GetById(id);
            if (peripheral == null)
            {
                return NotFound();
            }
            await _repo.Delete(id);
            return NoContent();
        }

       
    }
}

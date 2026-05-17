using CatalogService.Domain;
using CatalogService.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiclesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VehiclesController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all available vehicles
        /// </summary>
        /// <returns>List of vehicles</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetVehicles()
        {
            var vehicles = await _context.Vehicles.ToListAsync();
            return Ok(vehicles);
        }

        /// <summary>
        /// Create a new vehicle
        /// </summary>
        /// <param name="vehicle">Vehicle object</param>
        /// <returns>Created vehicle</returns>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateVehicle(Vehicle vehicle)
        {
            vehicle.Id = Guid.NewGuid();

            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();

            return Ok(vehicle);
        }

        /// <summary>
        /// Update vehicle stock
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateVehicle(Guid id, Vehicle updatedVehicle)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);

            if (vehicle == null)
                return NotFound();

            vehicle.Name = updatedVehicle.Name;
            vehicle.Type = updatedVehicle.Type;
            vehicle.PricePerDay = updatedVehicle.PricePerDay;
            vehicle.Stock = updatedVehicle.Stock;

            await _context.SaveChangesAsync();

            return Ok(vehicle);
        }

        /// <summary>
        /// Delete vehicle
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteVehicle(Guid id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);

            if (vehicle == null)
                return NotFound();

            _context.Vehicles.Remove(vehicle);
            await _context.SaveChangesAsync();

            return Ok("Vehicle deleted successfully");
        }

        /// <summary>
        /// Search vehicles by type
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> SearchVehicles(string type)
        {
            var vehicles = await _context.Vehicles
                .Where(v => v.Type.Contains(type))
                .ToListAsync();

            return Ok(vehicles);
        }
    }
}
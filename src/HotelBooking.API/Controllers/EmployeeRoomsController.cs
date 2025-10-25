using Microsoft.AspNetCore.Mvc;
using HotelBooking.API.Models.ViewModels.EmployeeRoom;
using HotelBooking.API.Services.Interfaces;

namespace HotelBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [ApiConventionType(typeof(DefaultApiConventions))]
    public class EmployeeRoomsController : ControllerBase
    {
        private readonly IEmployeeRoomService _employeeRoomService;

        public EmployeeRoomsController(IEmployeeRoomService employeeRoomService)
        {
            _employeeRoomService = employeeRoomService;
        }

        /// <summary>
        /// Get all employee-room relationships
        /// </summary>
        /// <returns>List of employee-room relationships</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<EmployeeRoomViewModel>>> GetEmployeeRooms()
        {
            try
            {
                var employeeRooms = await _employeeRoomService.GetAllEmployeeRoomsAsync();
                return Ok(employeeRooms);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while retrieving employee-room relationships.", details = ex.Message });
            }
        }

        /// <summary>
        /// Get employee-room relationship by ID
        /// </summary>
        /// <param name="id">Employee-room relationship ID</param>
        /// <returns>Employee-room relationship details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<EmployeeRoomViewModel>> GetEmployeeRoom(int id)
        {
            try
            {
                var employeeRoom = await _employeeRoomService.GetEmployeeRoomByIdAsync(id);
                if (employeeRoom == null)
                {
                    return NotFound(new { error = $"Employee-room relationship with ID {id} not found." });
                }
                return Ok(employeeRoom);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while retrieving the employee-room relationship.", details = ex.Message });
            }
        }

        /// <summary>
        /// Create a new employee-room relationship
        /// </summary>
        /// <param name="request">Employee-room relationship data</param>
        /// <returns>Created employee-room relationship</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<EmployeeRoomViewModel>> CreateEmployeeRoom(CreateEmployeeRoomRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var employeeRoom = await _employeeRoomService.CreateEmployeeRoomAsync(request);
                return CreatedAtAction(nameof(GetEmployeeRoom), new { id = employeeRoom.Id }, employeeRoom);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while creating the employee-room relationship.", details = ex.Message });
            }
        }

        /// <summary>
        /// Update employee-room relationship
        /// </summary>
        /// <param name="id">Employee-room relationship ID</param>
        /// <param name="request">Updated employee-room relationship data</param>
        /// <returns>Updated employee-room relationship</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<EmployeeRoomViewModel>> UpdateEmployeeRoom(int id, UpdateEmployeeRoomRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var employeeRoom = await _employeeRoomService.UpdateEmployeeRoomAsync(id, request);
                if (employeeRoom == null)
                {
                    return NotFound(new { error = $"Employee-room relationship with ID {id} not found." });
                }

                return Ok(employeeRoom);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while updating the employee-room relationship.", details = ex.Message });
            }
        }

        /// <summary>
        /// Delete employee-room relationship
        /// </summary>
        /// <param name="id">Employee-room relationship ID</param>
        /// <returns>No content</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteEmployeeRoom(int id)
        {
            try
            {
                var result = await _employeeRoomService.DeleteEmployeeRoomAsync(id);
                if (!result)
                {
                    return NotFound(new { error = $"Employee-room relationship with ID {id} not found." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while deleting the employee-room relationship.", details = ex.Message });
            }
        }

        /// <summary>
        /// Get employee-room relationships by employee ID
        /// </summary>
        /// <param name="employeeId">Employee ID</param>
        /// <returns>List of employee-room relationships</returns>
        [HttpGet("by-employee/{employeeId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<EmployeeRoomViewModel>>> GetByEmployeeId(int employeeId)
        {
            try
            {
                var employeeRooms = await _employeeRoomService.GetByEmployeeIdAsync(employeeId);
                return Ok(employeeRooms);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while retrieving employee-room relationships.", details = ex.Message });
            }
        }

        /// <summary>
        /// Get employee-room relationships by room ID
        /// </summary>
        /// <param name="roomId">Room ID</param>
        /// <returns>List of employee-room relationships</returns>
        [HttpGet("by-room/{roomId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<EmployeeRoomViewModel>>> GetByRoomId(int roomId)
        {
            try
            {
                var employeeRooms = await _employeeRoomService.GetByRoomIdAsync(roomId);
                return Ok(employeeRooms);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while retrieving employee-room relationships.", details = ex.Message });
            }
        }
    }
}
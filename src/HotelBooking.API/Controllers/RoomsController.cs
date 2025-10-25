using Microsoft.AspNetCore.Mvc;
using HotelBooking.API.Models.ViewModels.Room;
using HotelBooking.API.Services.Interfaces;

namespace HotelBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [ApiConventionType(typeof(DefaultApiConventions))]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        /// <summary>
        /// Get all rooms
        /// </summary>
        /// <returns>List of rooms</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<RoomViewModel>>> GetRooms()
        {
            try
            {
                var rooms = await _roomService.GetAllRoomsAsync();
                return Ok(rooms);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while retrieving rooms.", details = ex.Message });
            }
        }

        /// <summary>
        /// Get room by ID
        /// </summary>
        /// <param name="id">Room ID</param>
        /// <returns>Room details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<RoomViewModel>> GetRoom(int id)
        {
            try
            {
                var room = await _roomService.GetRoomByIdAsync(id);
                if (room == null)
                {
                    return NotFound(new { error = $"Room with ID {id} not found." });
                }
                return Ok(room);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while retrieving the room.", details = ex.Message });
            }
        }

        /// <summary>
        /// Create a new room
        /// </summary>
        /// <param name="request">Room data</param>
        /// <returns>Created room</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<RoomViewModel>> CreateRoom(CreateRoomRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var room = await _roomService.CreateRoomAsync(request);
                return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while creating the room.", details = ex.Message });
            }
        }

        /// <summary>
        /// Update room
        /// </summary>
        /// <param name="id">Room ID</param>
        /// <param name="request">Updated room data</param>
        /// <returns>Updated room</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<RoomViewModel>> UpdateRoom(int id, UpdateRoomRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var room = await _roomService.UpdateRoomAsync(id, request);
                if (room == null)
                {
                    return NotFound(new { error = $"Room with ID {id} not found." });
                }

                return Ok(room);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while updating the room.", details = ex.Message });
            }
        }

        /// <summary>
        /// Delete room
        /// </summary>
        /// <param name="id">Room ID</param>
        /// <returns>No content</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            try
            {
                var result = await _roomService.DeleteRoomAsync(id);
                if (!result)
                {
                    return NotFound(new { error = $"Room with ID {id} not found." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while deleting the room.", details = ex.Message });
            }
        }

        /// <summary>
        /// Get available rooms for a date range
        /// </summary>
        /// <param name="startDate">Start date</param>
        /// <param name="endDate">End date</param>
        /// <returns>List of available rooms</returns>
        [HttpGet("available")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<RoomViewModel>>> GetAvailableRooms(DateTime startDate, DateTime endDate)
        {
            if (startDate >= endDate)
            {
                return BadRequest(new { error = "Start date must be before end date." });
            }

            try
            {
                var rooms = await _roomService.GetAvailableRoomsAsync(startDate, endDate);
                return Ok(rooms);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while retrieving available rooms.", details = ex.Message });
            }
        }
    }
}
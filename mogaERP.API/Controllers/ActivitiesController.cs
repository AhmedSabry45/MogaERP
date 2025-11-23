using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaERP.Domain.Contracts.CRMModule.Activities;
using mogaERP.Domain.Enums;
using mogaERP.Domain.Interfaces.CRMModule;
using System.Runtime.Serialization;

namespace mogaERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivitiesController : BaseApiController
    {
        private readonly ICallActivityService _callService;
        private readonly IMeetingActivityService _meetingService;
        private readonly IFollowUpActivityService _followUpService;

        public ActivitiesController(
            ICallActivityService callService,
            IMeetingActivityService meetingService,
            IFollowUpActivityService followUpService)
        {
            _callService = callService;
            _meetingService = meetingService;
            _followUpService = followUpService;
        }
        // CALL ACTIVITIES

        [HttpPost("Calls/Add")]
        public async Task<IActionResult> AddCall([FromBody] CallActivityRequest model, CancellationToken cancellationToken)
        {
            var result = await _callService.CreateAsync(model, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("Calls/Update/{id}")]
        public async Task<IActionResult> UpdateCall(int id, [FromBody] CallActivityRequest model, CancellationToken cancellationToken)
        {
            var result = await _callService.UpdateAsync(id, model, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("Calls/Delete/{id}")]
        public async Task<IActionResult> DeleteCall(int id, CancellationToken cancellationToken)
        {
            var result = await _callService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("Calls/{id}")]
        public async Task<IActionResult> GetCallById(int id, CancellationToken cancellationToken)
        {
            var result = await _callService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpGet("Calls")]
        public async Task<IActionResult> GetAllCalls([FromQuery] SearchRequest request, CancellationToken cancellationToken)
        {
            var result = await _callService.GetAllAsync(request, cancellationToken);
            return Ok(result);
        }
        [HttpGet]
        [Route("GetCallTypes")]
        public IActionResult GetCallsTypes()
        {
            var types = Enum.GetValues(typeof(CallType))
                .Cast<CallType>()
                .Select(e => new
                {
                    Id = (int)e,
                    Name = GetEnumDisplayName(e)
                })
                .ToList();

            return Ok(types);
        }

        private static string GetEnumDisplayName(CallType type)
        {
            var member = type.GetType().GetMember(type.ToString()).FirstOrDefault();
            var attribute = member?.GetCustomAttributes(false)
                .OfType<EnumMemberAttribute>()
                .FirstOrDefault();

            return attribute?.Value ?? type.ToString();
        }


        // MEETING ACTIVITIES

        [HttpPost("Meetings/Add")]
        public async Task<IActionResult> AddMeeting([FromBody] MeetingActivityRequest model, CancellationToken cancellationToken)
        {
            var result = await _meetingService.CreateAsync(model, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("Meetings/Update/{id}")]
        public async Task<IActionResult> UpdateMeeting(int id, [FromBody] MeetingActivityRequest model, CancellationToken cancellationToken)
        {
            var result = await _meetingService.UpdateAsync(id, model, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("Meetings/Delete/{id}")]
        public async Task<IActionResult> DeleteMeeting(int id, CancellationToken cancellationToken)
        {
            var result = await _meetingService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("Meetings/{id}")]
        public async Task<IActionResult> GetMeetingById(int id, CancellationToken cancellationToken)
        {
            var result = await _meetingService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpGet("Meetings")]
        public async Task<IActionResult> GetAllMeetings([FromQuery] SearchRequest request, CancellationToken cancellationToken)
        {
            var result = await _meetingService.GetAllAsync(request, cancellationToken);
            return Ok(result);
        }

        // FOLLOW-UP ACTIVITIES

        [HttpPost("FollowUps/Add")]
        public async Task<IActionResult> AddFollowUp([FromBody] FollowUpActivityRequest model, CancellationToken cancellationToken)
        {
            var result = await _followUpService.CreateAsync(model, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("FollowUps/Update/{id}")]
        public async Task<IActionResult> UpdateFollowUp(int id, [FromBody] FollowUpActivityRequest model, CancellationToken cancellationToken)
        {
            var result = await _followUpService.UpdateAsync(id, model, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("FollowUps/Delete/{id}")]
        public async Task<IActionResult> DeleteFollowUp(int id, CancellationToken cancellationToken)
        {
            var result = await _followUpService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("FollowUps/{id}")]
        public async Task<IActionResult> GetFollowUpById(int id, CancellationToken cancellationToken)
        {
            var result = await _followUpService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpGet("FollowUps")]
        public async Task<IActionResult> GetAllFollowUps([FromQuery] SearchRequest request, CancellationToken cancellationToken)
        {
            var result = await _followUpService.GetAllAsync(request, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetOutCome")]
        public IActionResult GetOutCome()
        {
            var Outcomes = Enum.GetValues(typeof(Outcome))
               .Cast<Outcome>()
                .Select(e => new
                {
                    Id = (int)e,
                    Name = GetEnumDisplayName(e)
                })
                .ToList();

            return Ok(Outcomes);
        }

        private static string GetEnumDisplayName(Outcome Outcome)
        {
            var member = Outcome.GetType().GetMember(Outcome.ToString()).FirstOrDefault();
            var attribute = member?.GetCustomAttributes(false)
                .OfType<EnumMemberAttribute>()
                .FirstOrDefault();

            return attribute?.Value ?? Outcome.ToString();
        }

    }
}

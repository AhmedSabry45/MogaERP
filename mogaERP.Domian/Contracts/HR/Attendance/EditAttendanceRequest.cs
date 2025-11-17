namespace mogaERP.Application.Features.Attendance.Requests
{
    public class EditAttendanceRequest
    {
        public double? TotalDays { get; set; }
        public double? AdditionalDiscount { get; set; }
        public double? NetDays { get; set; }
    }
}

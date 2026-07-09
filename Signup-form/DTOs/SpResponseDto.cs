namespace Signup_form.DTOs
{
    public class SpResponseDto
    {
        public int ResponseCode { get; set; }
        public string ResponseMessage { get; set; } = string.Empty;
        public int? NewTokenId { get; set; }
    }
}

namespace AuthorizationApplication.DTOs
{
    public class ErrorResponseDto
    {
        public string Message { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Details { get; set; } = string.Empty;
    }
}

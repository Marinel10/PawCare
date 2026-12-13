namespace PawCare.ViewModels
{

    public class ErrorViewModel
    {
        public int StatusCode { get; set; }

        public string Title { get; set; } = null!;

        public string Label { get; set; } = null!;

        public string Message { get; set; } = null!;

        public string Icon { get; set; } = null!;

        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}

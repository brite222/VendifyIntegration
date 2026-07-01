namespace VendifyIntegration.Models
{
    public class MyStoreResponseModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string WhatsAppNumber { get; set; }
        public string InstagramHandle { get; set; }
        public string FacebookPageUrl { get; set; }
        public string TwitterHandle { get; set; }
        public string SupportEmail { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
    }



    public class MyStoreApiResponseModel
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public MyStoreResponseModel Data { get; set; }
        public object Errors { get; set; }
    }

}

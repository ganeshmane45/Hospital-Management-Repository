namespace Hospital_Management.Helper
{
    namespace MallManagementSystem.Helper
    {
        public class ApiResponse<T>
        {
            public string Message { get; set; }
            public T Data { get; set; }
            public bool Status { get; set; }

            public ApiResponse()
            {

            }

            public ApiResponse(string Message, T Data, bool Status)
            {
                this.Message = Message;
                this.Data = Data;
                this.Status = Status;
            }

            public static ApiResponse<T> Success(string Message, T Data = default)
            {
                return new ApiResponse<T>(Message, Data, true);
            }

            public static ApiResponse<T> Failed(string Message, T Data = default)
            {
                return new ApiResponse<T>(Message, Data, false);
            }
        }
    }

}

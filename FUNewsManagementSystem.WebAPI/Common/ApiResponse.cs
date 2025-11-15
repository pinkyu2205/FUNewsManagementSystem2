namespace FUNewsManagementSystem.WebAPI.Common
{
    public class ApiResponse<T>
    {
        public string Message { get; set; }
        public int StatusCode { get; set; }
        public T Data { get; set; }

        public ApiResponse(int statusCode, string message, T data)
        {
            StatusCode = statusCode;
            Message = message;
            Data = data;
        }

        public static ApiResponse<T> Success(T data, string message = "Success")
        {
            return new ApiResponse<T>(200, message, data);
        }

        public static ApiResponse<T> NotFound(string message = "Not Found")
        {
            return new ApiResponse<T>(404, message, default(T));
        }

        public static ApiResponse<T> BadRequest(string message = "Bad Request")
        {
            return new ApiResponse<T>(400, message, default(T));
        }

        public static ApiResponse<T> Unauthorized(string message = "Unauthorized")
        {
            return new ApiResponse<T>(401, message, default(T));
        }

        public static ApiResponse<T> ServerError(string message = "Internal Server Error")
        {
            return new ApiResponse<T>(500, message, default(T));
        }
    }
}

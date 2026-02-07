using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Sportify.Application.Bases
{
    
    public class Response<T> where T : class
    {
        public HttpStatusCode StatusCode { get; set; } //indicates the status of the response
        public string Message { get; set; } //provides additional information about the response

        [JsonIgnore (Condition = JsonIgnoreCondition.WhenWritingNull)] //Search on its properties
        public T? Data { get; set; } 

        public static Response<T> Success(T data, string message = "Request successful")
        {
            return new Response<T>
            {
                StatusCode = HttpStatusCode.OK,
                Message = message,
                Data = data
            };
        }
        public static Response<T> Created (T data, string message = "Resource created successfully")
        {
            return new Response<T>
            {
                StatusCode = HttpStatusCode.Created,
                Message = message,
                Data = data
            };
        }
        public static Response<T> NotFound(string message = "Resource not found")
        {
            return new Response<T>
            {
                StatusCode = HttpStatusCode.NotFound,
                Message = message,
                Data = null
            };
        }

        public static Response<T> BadRequest(string message = "Bad request")
        {
            return new Response<T>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Message = message,
                Data = null
            };
        }
        public static Response<T> Unauthorized(string message = "Unauthorized access")
        {
            return new Response<T>
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Message = message,
                Data = null
            };
        }

        public static Response<T> Forbidden(string message = "Forbidden access")
        {
            return new Response<T>
            {
                StatusCode = HttpStatusCode.Forbidden,
                Message = message,
                Data = null
            };
        }
    }
}

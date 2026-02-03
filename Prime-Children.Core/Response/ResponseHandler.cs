using Prime_Children.Data.Resources;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Core.Response
{
    public static  class ResponseHandler
    {
        public static Response<bool> Deleted<T>(string Message = null)
        {
            return new Response<bool>()
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Succeeded = true,
                Message = Message == null ? SharedResourcesKeys.Deleted : Message,
                Data = true
            };
        }
        public static Response<T> Success<T>(T entity, object Meta = null)
        {
            return new Response<T>()
            {
                Data = entity,
                StatusCode = System.Net.HttpStatusCode.OK,
                Succeeded = true,
                Meta=Meta,
                Message = SharedResourcesKeys.Success,
               
            };
        }
        public static Response<T> Unauthorized<T>(string Message = null)
        {
            return new Response<T>()
            {
                StatusCode = System.Net.HttpStatusCode.Unauthorized,
                Succeeded = true,
                Message = Message == null ? SharedResourcesKeys.UnAuthorized : Message
            };
        }
        public static Response<T> BadRequest<T>(string Message = null , List<string> errors=null )
        {
            return new Response<T>()
            {
                StatusCode = System.Net.HttpStatusCode.BadRequest,
                Succeeded = false,
                Message = Message == null ? "Bad Request" : Message,
                Errors = errors,

            };
        }
        public static Response<T> UnprocessableEntity<T>(string Message = null)
        {
            return new Response<T>()
            {
                StatusCode = System.Net.HttpStatusCode.UnprocessableEntity,
                Succeeded = false,
                Message = Message == null ? "Unprocessable Entity" : Message
            };
        }

        public static Response<T> NotFound<T>(string message = null)
        {
            return new Response<T>()
            {
                StatusCode = System.Net.HttpStatusCode.NotFound,
                Succeeded = false,
                Message = message == null ? SharedResourcesKeys.NotFound : message
            };
        }

        public  static Response<T> Created<T>(T entity, string? message = null, object? Meta = null)
        {
            return new Response<T>()
            {
                Data = entity,
                StatusCode = System.Net.HttpStatusCode.Created,
                Succeeded = true,
                Message = message ?? SharedResourcesKeys.Created,
              
            };
        }
        public static Response<T> InternalServerError<T>(string message = null)
        {
            return new Response<T>()
            {
                StatusCode = System.Net.HttpStatusCode.InternalServerError,
                Succeeded = false,
                Message = message ?? SharedResourcesKeys.TryAgain
            };
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Prime_Children.Core.Response
{
    public static class ControllerResponseExtensions
    {
        public static IActionResult ToActionResult<T>(this ControllerBase controller, Response<T> response)
        {
            return response.StatusCode switch
            {
                HttpStatusCode.OK => controller.Ok(response),
                HttpStatusCode.Created => controller.Created(string.Empty, response),
                HttpStatusCode.BadRequest => controller.BadRequest(response),
                HttpStatusCode.Unauthorized => controller.Unauthorized(response),
                HttpStatusCode.NotFound => controller.NotFound(response),
                HttpStatusCode.UnprocessableEntity => controller.UnprocessableEntity(response),
                HttpStatusCode.InternalServerError => controller.StatusCode(500, response),
                _ => controller.Ok(response)
            };
        }
    }
}

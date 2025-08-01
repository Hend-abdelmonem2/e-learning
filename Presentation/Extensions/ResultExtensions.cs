
using Domain;
using FluentResults;
using Microsoft.AspNetCore.Mvc;

namespace Presentation;

public static class ResultExtensions
{
    public static IActionResult GetSuccessOrValidationProblem<TResult>(this TResult result, ControllerBase controller) 
        where TResult : ResultBase
    {
        if (result.IsFailed)
        {
            foreach (var error in result.Errors)
            {
                controller.ModelState.AddModelError(error.GetName(), error.Message);
            }
            return controller.ValidationProblem(controller.ModelState);
        }
        return controller.Ok();
    }

    public static ActionResult<T> GetValueOrValidationProblem<T>(this Result<T> result, ControllerBase controller)
    {
        if (result.IsFailed)
        {
            foreach (var error in result.Errors)
            {
                controller.ModelState.AddModelError(error.GetName(), error.Message);
            }
            return controller.ValidationProblem(controller.ModelState);
        }
        return result.Value;
    }

    public static IActionResult GetCreatedOrValidationProblem<T>(this Result<T> result, ControllerBase controller, string actionName)
    {
        if (result.IsFailed)
        {
            foreach (var error in result.Errors)
            {
                controller.ModelState.AddModelError(error.GetName(), error.Message);
            }
            return controller.ValidationProblem(controller.ModelState);
        }
        return controller.CreatedAtAction(actionName, result.Value);
    }
}

using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OrdersAPI.Filters;

public class ValidationFilter<T> : IAsyncActionFilter where T : class
{
    private readonly IValidator<T>? _validator;

    public ValidationFilter(IServiceProvider serviceProvider)
    {
        _validator = serviceProvider.GetService<IValidator<T>>();
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (_validator == null)
        {
            await next();
            return;
        }

        var param = context.ActionArguments
            .FirstOrDefault(p => p.Value is T).Value as T;

        if (param == null)
        {
            await next();
            return;
        }

        var validationResult = await _validator.ValidateAsync(param);

        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                context.ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }

            context.Result = new BadRequestObjectResult(context.ModelState);
            return;
        }

        await next();
    }
}
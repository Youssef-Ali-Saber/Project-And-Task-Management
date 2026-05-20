using FluentValidation;
using MediatR;
using ProjectAndTaskManagement.Application.Common.Exceptions;

namespace ProjectAndTaskManagement.Application.Common.Behaviors;


public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);

            // Run all validators associated with this request type concurrently
            var validationResults = await Task.WhenAll(
                validators.Select(v => v.ValidateAsync(context, cancellationToken))
            );

            // Collect any failures
            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            if (failures.Count != 0)
            {
                // If there are validation failures, throw an exception with the details
                throw new CustomValidationException(
                    failures.Select(f => new { f.PropertyName, f.ErrorMessage })
                    .ToDictionary(x => x.PropertyName, x => x.ErrorMessage)
                );
            }
        }

        // If validation passes, move to the next behavior or the final Request Handler
        return await next(cancellationToken);
    }
}
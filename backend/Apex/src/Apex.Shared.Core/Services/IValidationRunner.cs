using FluentValidation;

namespace Apex.Shared.Core.Services;

public interface IValidationRunner
{
    Task ValidateAsync<TModel>(TModel model, CancellationToken cancellationToken = default);
}

public sealed class ValidationRunner(IServiceProvider serviceProvider) : IValidationRunner
{
    public async Task ValidateAsync<TModel>(TModel model, CancellationToken cancellationToken = default)
    {
        var validatorType = typeof(IValidator<>).MakeGenericType(typeof(TModel));

        var validator = serviceProvider.GetService(validatorType)
            ?? throw new InvalidOperationException($"Validator for {typeof(TModel).Name} is not registered");

        var result = await ((IValidator<TModel>)validator).ValidateAsync(model, cancellationToken);
        if (!result.IsValid)
            throw new Exceptions.ValidationException(result.Errors
                .GroupBy(x => x.PropertyName)
                .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).ToArray()));
    }
}
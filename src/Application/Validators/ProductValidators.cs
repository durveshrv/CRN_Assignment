using Application.DTOs;
using FluentValidation;

namespace Application.Validators;
public sealed class CreateProductValidator : AbstractValidator<CreateProductRequest>
{ public CreateProductValidator() => RuleFor(x => x.ProductName).NotEmpty().MaximumLength(255); }
public sealed class UpdateProductValidator : AbstractValidator<UpdateProductRequest>
{ public UpdateProductValidator() => RuleFor(x => x.ProductName).NotEmpty().MaximumLength(255); }

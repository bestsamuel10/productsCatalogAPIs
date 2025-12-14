using FluentValidation;
using ProductCatalog.Application.Commands;

namespace ProductCatalog.Application.Validators
{
    public class CreateProductValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name is required")
                .MinimumLength(3).WithMessage("Product name must be at least 3 characters");

            RuleFor(x => x.SkuCode)
                .NotEmpty().WithMessage("SKU is required")
                .MinimumLength(5).WithMessage("SKU must be at least 5 characters");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than zero");

            RuleFor(x => x.Currency)
                .NotEmpty().WithMessage("Currency is required");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("CategoryId is required");
        }
    }
}
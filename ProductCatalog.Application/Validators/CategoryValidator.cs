using FluentValidation;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Application.Validators
{
    public class CategoryValidator : AbstractValidator<Category>
    {
        public CategoryValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MinimumLength(3);
        }
    }
}
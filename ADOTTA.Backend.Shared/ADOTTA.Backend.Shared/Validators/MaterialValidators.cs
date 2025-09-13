using FluentValidation;
using ADOTTA.Backend.Shared.DTOs.Materials;

namespace ADOTTA.Backend.Shared.Validators;

public class CreateMaterialDtoValidator : AbstractValidator<CreateMaterialDto>
{
    public CreateMaterialDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Material name is required")
            .MaximumLength(200).WithMessage("Material name cannot exceed 200 characters");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Material code is required")
            .MaximumLength(50).WithMessage("Material code cannot exceed 50 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Invalid material category");

        RuleFor(x => x.UnitPrice)
            .GreaterThanOrEqualTo(0).WithMessage("Unit price must be greater than or equal to 0");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stock quantity must be greater than or equal to 0");

        RuleFor(x => x.MinStockLevel)
            .GreaterThanOrEqualTo(0).WithMessage("Minimum stock level must be greater than or equal to 0");

        RuleFor(x => x.SupplierCode)
            .MaximumLength(50).WithMessage("Supplier code cannot exceed 50 characters");

        // SupplierName validation would need to be implemented based on actual DTO structure
    }
}

public class UpdateMaterialDtoValidator : AbstractValidator<UpdateMaterialDto>
{
    public UpdateMaterialDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Material ID must be greater than 0");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Material name is required")
            .MaximumLength(200).WithMessage("Material name cannot exceed 200 characters");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Material code is required")
            .MaximumLength(50).WithMessage("Material code cannot exceed 50 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Invalid material category");

        RuleFor(x => x.UnitPrice)
            .GreaterThanOrEqualTo(0).WithMessage("Unit price must be greater than or equal to 0");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stock quantity must be greater than or equal to 0");

        RuleFor(x => x.MinStockLevel)
            .GreaterThanOrEqualTo(0).WithMessage("Minimum stock level must be greater than or equal to 0");

        RuleFor(x => x.SupplierCode)
            .MaximumLength(50).WithMessage("Supplier code cannot exceed 50 characters");

        // SupplierName validation would need to be implemented based on actual DTO structure
    }
}

public class UpdateStockDtoValidator : AbstractValidator<UpdateStockDto>
{
    public UpdateStockDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Material ID must be greater than 0");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stock quantity must be greater than or equal to 0");
    }
}

using CityReport.Application.Common.Validation;
using CityReport.Domain.Constants;
using FluentValidation;

namespace CityReport.Application.Roles.UpdateRolePermissions;

public sealed class UpdateRolePermissionsCommandValidator : AbstractValidator<UpdateRolePermissionsCommand>
{
    public UpdateRolePermissionsCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.RoleName).RequiredText(256);
        RuleFor(x => x.Permissions).NotNull().WithErrorCode(ValidationCodes.Required)
            .Must(permissions => permissions.All(permission => AppPermissions.All.Contains(permission))).WithErrorCode(ValidationCodes.UnknownPermission);
    }
}

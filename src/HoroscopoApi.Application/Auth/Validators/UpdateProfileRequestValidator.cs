using FluentValidation;
using HoroscopoApi.Application.Auth.DTOs;

namespace HoroscopoApi.Application.Auth.Validators;

public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        RuleFor(x => x)
            .Must(x => x.Email is not null || x.NewPassword is not null || x.BirthDate.HasValue)
            .WithMessage("Se debe proporcionar al menos un campo para actualizar.")
            .OverridePropertyName("request");

        When(x => x.Email is not null, () =>
        {
            RuleFor(x => x.Email!)
                .EmailAddress().WithMessage("Formato de email inválido.")
                .MaximumLength(100).WithMessage("El email no puede superar los 100 caracteres.");
        });

        When(x => x.NewPassword is not null, () =>
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("La contraseña actual es requerida para cambiar la contraseña.");

            RuleFor(x => x.NewPassword!)
                .MinimumLength(8).WithMessage("La nueva contraseña debe tener al menos 8 caracteres.")
                .MaximumLength(100)
                .Matches("[A-Z]").WithMessage("La nueva contraseña debe contener al menos una letra mayúscula.")
                .Matches("[0-9]").WithMessage("La nueva contraseña debe contener al menos un número.");
        });

        When(x => x.BirthDate.HasValue, () =>
        {
            RuleFor(x => x.BirthDate!.Value)
                .Must(d => d < DateOnly.FromDateTime(DateTime.UtcNow))
                    .WithMessage("La fecha de nacimiento debe ser en el pasado.")
                .Must(d => d >= new DateOnly(1900, 1, 1))
                    .WithMessage("La fecha de nacimiento debe ser posterior al 1 de enero de 1900.");
        });
    }
}

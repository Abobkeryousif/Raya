namespace Raya.Application.Validtor
{
    public class UserDtoValidator : AbstractValidator<UserDto>
    {
        public UserDtoValidator()
        {
            RuleFor(un => un.Username)
                .NotEmpty().WithMessage("User Name Is Requierd")
                .MinimumLength(3).WithMessage("User Name Must be long then 3 characters");

            RuleFor(e => e.Email)
                .NotEmpty().WithMessage("Email Is Requierd")
                .EmailAddress().WithMessage("Invalid Email Format");

            RuleFor(l => l.Location)
                .MinimumLength(2).WithMessage("Must be long then 2 characters")
                .MaximumLength(30).WithMessage("Max Charchters Is 30");

            RuleFor(p => p.Phone)
                .NotEmpty().WithMessage("Phone Number Is Requierd")
                .MinimumLength(10).WithMessage("Phone Number Must be more then 10 number")
                .MaximumLength(15).WithMessage("Phone Number Must be less then 15 number");

            RuleFor(p => p.Password)
                .NotEmpty().WithMessage("Password Is Requierd")
                .MinimumLength(8).WithMessage("Password Must be more then 8 characters")
                .MaximumLength(15).WithMessage("Password must be less then 15 characters")
                .Matches(@"[A-Z]+").WithMessage("Password must contain at least one Uppercase letter")
                .Matches(@"[a-z]+").WithMessage("Password must contain at least one Lowercase letter")
                .Matches(@"[0-9]+").WithMessage("Password must contain at least one number");
        }
    }
}

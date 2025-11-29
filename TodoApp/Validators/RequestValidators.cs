using FluentValidation;
using TodoApp.DTOs;

namespace TodoApp.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
 .NotEmpty().WithMessage("Email is required")
       .EmailAddress().WithMessage("Email must be valid");

        RuleFor(x => x.Password)
  .NotEmpty().WithMessage("Password is required")
  .MinimumLength(6).WithMessage("Password must be at least 6 characters");
    }
}

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
 .NotEmpty().WithMessage("Email is required")
      .EmailAddress().WithMessage("Email must be valid");

        RuleFor(x => x.Password)
         .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters")
   .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter")
          .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter")
      .Matches(@"[0-9]").WithMessage("Password must contain at least one digit");

        RuleFor(x => x.ConfirmPassword)
          .NotEmpty().WithMessage("Confirm Password is required")
            .Equal(x => x.Password).WithMessage("Passwords do not match");
    }
}

public class CreateTodoItemRequestValidator : AbstractValidator<CreateTodoItemRequest>
{
    public CreateTodoItemRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(500).WithMessage("Title must not exceed 500 characters");
    }
}

public class UpdateTodoItemRequestValidator : AbstractValidator<UpdateTodoItemRequest>
{
    public UpdateTodoItemRequestValidator()
    {
        RuleFor(x => x.Title)
    .MaximumLength(500).WithMessage("Title must not exceed 500 characters")
    .When(x => !string.IsNullOrEmpty(x.Title));
    }
}

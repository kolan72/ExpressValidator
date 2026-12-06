# ValidationProfile Usage Examples

This document provides comprehensive examples of using `ValidationProfile<T>` and `ValidationProfile<T, TOptions>` in the ExpressValidator library.

## Table of Contents

1. [Basic Profile Example](#basic-profile-example)
2. [Parameterized Profile Example](#parameterized-profile-example)
3. [Profile Composition](#profile-composition)
4. [Conditional Validation](#conditional-validation)
5. [Testing Profiles](#testing-profiles)
6. [Real-World Scenarios](#real-world-scenarios)

---

## Basic Profile Example

### Model Classes

```csharp
public class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
}
```

### Creating a Simple Profile

```csharp
using ExpressValidator;

public class PersonValidationProfile : ValidationProfile<Person>
{
    public override void Configure(ExpressValidatorBuilder<Person> builder)
    {
        builder.AddProperty(p => p.FirstName)
               .WithValidation(v => v.NotEmpty()
                                    .MaximumLength(50)
                                    .WithMessage("First name is required and must be less than 50 characters"));

        builder.AddProperty(p => p.LastName)
               .WithValidation(v => v.NotEmpty()
                                    .MaximumLength(50)
                                    .WithMessage("Last name is required and must be less than 50 characters"));

        builder.AddProperty(p => p.Age)
               .WithValidation(v => v.GreaterThan(0)
                                    .LessThan(150)
                                    .WithMessage("Age must be between 1 and 149"));

        builder.AddProperty(p => p.Email)
               .WithValidation(v => v.NotEmpty()
                                    .EmailAddress()
                                    .WithMessage("A valid email address is required"));
    }
}
```

### Using the Profile

#### Method 1: Direct Usage with ForProfile

```csharp
var profile = new PersonValidationProfile();
var validator = ExpressValidator.ForProfile(profile).Build();

var person = new Person 
{ 
    FirstName = "John",
    LastName = "Doe",
    Age = 30,
    Email = "john.doe@example.com"
};

var result = validator.Validate(person);

if (!result.IsValid)
{
    foreach (var error in result.Errors)
    {
        Console.WriteLine($"{error.PropertyName}: {error.ErrorMessage}");
    }
}
```

#### Method 2: Combining Profile with Additional Rules

```csharp
var validator = new ExpressValidatorBuilder<Person>()
    .ApplyProfile(new PersonValidationProfile())
    .AddProperty(p => p.PhoneNumber)
    .WithValidation(v => v.Matches(@"^\d{3}-\d{3}-\d{4}$")
                          .WithMessage("Phone must be in format XXX-XXX-XXXX"))
    .Build();

var result = validator.Validate(person);
```

#### Method 3: With Validation Mode

```csharp
// Stop on first failure
var validator = ExpressValidator.ForProfile(
    new PersonValidationProfile(), 
    OnFirstPropertyValidatorFailed.Break
).Build();

var result = validator.Validate(person);
```

---

## Parameterized Profile Example

### Options Class

```csharp
public class PersonValidationOptions
{
    public int MaxNameLength { get; set; } = 50;
    public int MinAge { get; set; } = 0;
    public int MaxAge { get; set; } = 150;
    public bool RequireEmail { get; set; } = true;
    public bool RequirePhoneNumber { get; set; } = false;
    public string PhoneNumberPattern { get; set; } = @"^\d{3}-\d{3}-\d{4}$";
}
```

### Creating a Parameterized Profile

```csharp
public class ConfigurablePersonValidationProfile : ValidationProfile<Person, PersonValidationOptions>
{
    public override void Configure(ExpressValidatorBuilder<Person, PersonValidationOptions> builder)
    {
        builder.AddProperty(p => p.FirstName)
               .WithValidation((opts, v) => v.NotEmpty()
                                             .MaximumLength(opts.MaxNameLength));

        builder.AddProperty(p => p.LastName)
               .WithValidation((opts, v) => v.NotEmpty()
                                             .MaximumLength(opts.MaxNameLength));

        builder.AddProperty(p => p.Age)
               .WithValidation((opts, v) => v.GreaterThan(opts.MinAge)
                                             .LessThan(opts.MaxAge));

        builder.AddProperty(p => p.Email)
               .WithValidation((opts, v) =>
               {
                   var validator = v.EmailAddress();
                   if (opts.RequireEmail)
                   {
                       validator = validator.NotEmpty();
                   }
                   return validator;
               });

        builder.AddProperty(p => p.PhoneNumber)
               .WithValidation((opts, v) =>
               {
                   if (opts.RequirePhoneNumber)
                   {
                       return v.NotEmpty().Matches(opts.PhoneNumberPattern);
                   }
                   return v.Matches(opts.PhoneNumberPattern).When(p => !string.IsNullOrEmpty(p.PhoneNumber));
               });
    }
}
```

### Using Parameterized Profiles

#### Single Use

```csharp
var profile = new ConfigurablePersonValidationProfile();
var options = new PersonValidationOptions
{
    MaxNameLength = 100,
    MinAge = 18,
    MaxAge = 65,
    RequireEmail = true,
    RequirePhoneNumber = true
};

var validator = ExpressValidator.ForProfile(profile).Build(options);
var result = validator.Validate(person);
```

#### Reusing Builder with Different Options

```csharp
var profile = new ConfigurablePersonValidationProfile();
var builder = ExpressValidator.ForProfile(profile);

// Strict validation for user registration
var registrationOptions = new PersonValidationOptions
{
    MaxNameLength = 50,
    MinAge = 18,
    MaxAge = 100,
    RequireEmail = true,
    RequirePhoneNumber = true,
    PhoneNumberPattern = @"^\d{3}-\d{3}-\d{4}$"
};

var registrationValidator = builder.Build(registrationOptions);
var registrationResult = registrationValidator.Validate(newUser);

// Lenient validation for profile updates
var updateOptions = new PersonValidationOptions
{
    MaxNameLength = 100,
    MinAge = 0,
    MaxAge = 150,
    RequireEmail = false,
    RequirePhoneNumber = false
};

var updateValidator = builder.Build(updateOptions);
var updateResult = updateValidator.Validate(existingUser);
```

---

## Profile Composition

### Multiple Focused Profiles

```csharp
// Basic identity validation
public class PersonIdentityProfile : ValidationProfile<Person>
{
    public override void Configure(ExpressValidatorBuilder<Person> builder)
    {
        builder.AddProperty(p => p.FirstName)
               .WithValidation(v => v.NotEmpty().MaximumLength(50));
        
        builder.AddProperty(p => p.LastName)
               .WithValidation(v => v.NotEmpty().MaximumLength(50));
        
        builder.AddProperty(p => p.Age)
               .WithValidation(v => v.GreaterThan(0).LessThan(150));
    }
}

// Contact information validation
public class PersonContactProfile : ValidationProfile<Person>
{
    public override void Configure(ExpressValidatorBuilder<Person> builder)
    {
        builder.AddProperty(p => p.Email)
               .WithValidation(v => v.NotEmpty().EmailAddress());
        
        builder.AddProperty(p => p.PhoneNumber)
               .WithValidation(v => v.Matches(@"^\d{3}-\d{3}-\d{4}$")
                                    .When(p => !string.IsNullOrEmpty(p.PhoneNumber)));
    }
}

// Address validation (assuming extended Person class)
public class PersonAddressProfile : ValidationProfile<Person>
{
    public override void Configure(ExpressValidatorBuilder<Person> builder)
    {
        builder.AddProperty(p => p.Street)
               .WithValidation(v => v.NotEmpty().MaximumLength(100));
        
        builder.AddProperty(p => p.City)
               .WithValidation(v => v.NotEmpty().MaximumLength(50));
        
        builder.AddProperty(p => p.ZipCode)
               .WithValidation(v => v.Matches(@"^\d{5}(-\d{4})?$"));
    }
}
```

### Composing Profiles

```csharp
// Basic profile for quick validation
var basicValidator = new ExpressValidatorBuilder<Person>()
    .ApplyProfile(new PersonIdentityProfile())
    .Build();

// Full profile for complete validation
var fullValidator = new ExpressValidatorBuilder<Person>()
    .ApplyProfile(new PersonIdentityProfile())
    .ApplyProfile(new PersonContactProfile())
    .ApplyProfile(new PersonAddressProfile())
    .Build();

// Custom composition
var customValidator = new ExpressValidatorBuilder<Person>()
    .ApplyProfile(new PersonIdentityProfile())
    .ApplyProfile(new PersonContactProfile())
    // Add one-off rule not in any profile
    .AddProperty(p => p.PreferredName)
    .WithValidation(v => v.MaximumLength(50))
    .Build();
```

---

## Conditional Validation

### Context-Based Profile Selection

```csharp
public class ValidationContext
{
    public bool IsNewUser { get; set; }
    public bool RequireAddress { get; set; }
    public bool RequireEmploymentInfo { get; set; }
}

public static class PersonValidatorFactory
{
    public static IExpressValidator<Person> CreateValidator(ValidationContext context)
    {
        var builder = new ExpressValidatorBuilder<Person>()
            .ApplyProfile(new PersonIdentityProfile())
            .ApplyProfile(new PersonContactProfile());

        if (context.IsNewUser)
        {
            // Additional validation for new users
            builder.AddProperty(p => p.Password)
                   .WithValidation(v => v.NotEmpty()
                                        .MinimumLength(8)
                                        .Matches(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d@$!%*#?&]+$"));
        }

        if (context.RequireAddress)
        {
            builder.ApplyProfile(new PersonAddressProfile());
        }

        if (context.RequireEmploymentInfo)
        {
            builder.ApplyProfile(new EmploymentValidationProfile());
        }

        return builder.Build();
    }
}

// Usage
var newUserValidator = PersonValidatorFactory.CreateValidator(new ValidationContext 
{ 
    IsNewUser = true, 
    RequireAddress = true,
    RequireEmploymentInfo = false 
});

var updateValidator = PersonValidatorFactory.CreateValidator(new ValidationContext 
{ 
    IsNewUser = false, 
    RequireAddress = false,
    RequireEmploymentInfo = false 
});
```

---

## Testing Profiles

### Unit Testing Individual Profiles

```csharp
using Xunit;
using FluentValidation.Results;

public class PersonValidationProfileTests
{
    private readonly PersonValidationProfile _profile;
    private readonly IExpressValidator<Person> _validator;

    public PersonValidationProfileTests()
    {
        _profile = new PersonValidationProfile();
        _validator = ExpressValidator.ForProfile(_profile).Build();
    }

    [Fact]
    public void Validate_ValidPerson_ReturnsSuccess()
    {
        // Arrange
        var person = new Person
        {
            FirstName = "John",
            LastName = "Doe",
            Age = 30,
            Email = "john.doe@example.com"
        };

        // Act
        var result = _validator.Validate(person);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_EmptyFirstName_ReturnsError()
    {
        // Arrange
        var person = new Person
        {
            FirstName = "",
            LastName = "Doe",
            Age = 30,
            Email = "john.doe@example.com"
        };

        // Act
        var result = _validator.Validate(person);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(Person.FirstName));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(150)]
    [InlineData(200)]
    public void Validate_InvalidAge_ReturnsError(int age)
    {
        // Arrange
        var person = new Person
        {
            FirstName = "John",
            LastName = "Doe",
            Age = age,
            Email = "john.doe@example.com"
        };

        // Act
        var result = _validator.Validate(person);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(Person.Age));
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("@example.com")]
    [InlineData("user@")]
    [InlineData("")]
    public void Validate_InvalidEmail_ReturnsError(string email)
    {
        // Arrange
        var person = new Person
        {
            FirstName = "John",
            LastName = "Doe",
            Age = 30,
            Email = email
        };

        // Act
        var result = _validator.Validate(person);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(Person.Email));
    }
}
```

### Testing Parameterized Profiles

```csharp
public class ConfigurablePersonValidationProfileTests
{
    private readonly ConfigurablePersonValidationProfile _profile;

    public ConfigurablePersonValidationProfileTests()
    {
        _profile = new ConfigurablePersonValidationProfile();
    }

    [Fact]
    public void Validate_WithStrictOptions_EnforcesStrictRules()
    {
        // Arrange
        var options = new PersonValidationOptions
        {
            MaxNameLength = 10,
            MinAge = 18,
            MaxAge = 65,
            RequireEmail = true
        };

        var validator = ExpressValidator.ForProfile(_profile).Build(options);
        var person = new Person
        {
            FirstName = "VeryLongFirstName", // Exceeds max length
            LastName = "Doe",
            Age = 17, // Below min age
            Email = "" // Required but empty
        };

        // Act
        var result = validator.Validate(person);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(Person.FirstName));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(Person.Age));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(Person.Email));
    }

    [Fact]
    public void Validate_WithLenientOptions_AllowsMoreFlexibility()
    {
        // Arrange
        var options = new PersonValidationOptions
        {
            MaxNameLength = 100,
            MinAge = 0,
            MaxAge = 150,
            RequireEmail = false
        };

        var validator = ExpressValidator.ForProfile(_profile).Build(options);
        var person = new Person
        {
            FirstName = "VeryLongFirstName",
            LastName = "Doe",
            Age = 17,
            Email = "" // Not required
        };

        // Act
        var result = validator.Validate(person);

        // Assert
        Assert.True(result.IsValid);
    }
}
```

---

## Real-World Scenarios

### Scenario 1: User Registration System

```csharp
// Different validation rules for different registration types
public class BasicRegistrationProfile : ValidationProfile<UserRegistration>
{
    public override void Configure(ExpressValidatorBuilder<UserRegistration> builder)
    {
        builder.AddProperty(u => u.Username)
               .WithValidation(v => v.NotEmpty()
                                    .MinimumLength(3)
                                    .MaximumLength(20)
                                    .Matches(@"^[a-zA-Z0-9_]+$"));

        builder.AddProperty(u => u.Email)
               .WithValidation(v => v.NotEmpty().EmailAddress());

        builder.AddProperty(u => u.Password)
               .WithValidation(v => v.NotEmpty()
                                    .MinimumLength(8)
                                    .Matches(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d@$!%*#?&]+$"));
    }
}

public class PremiumRegistrationProfile : ValidationProfile<UserRegistration>
{
    public override void Configure(ExpressValidatorBuilder<UserRegistration> builder)
    {
        // Apply basic registration rules
        new BasicRegistrationProfile().Configure(builder);

        // Add premium-specific rules
        builder.AddProperty(u => u.CompanyName)
               .WithValidation(v => v.NotEmpty().MaximumLength(100));

        builder.AddProperty(u => u.TaxId)
               .WithValidation(v => v.NotEmpty()
                                    .Matches(@"^\d{2}-\d{7}$"));
    }
}
```

### Scenario 2: Multi-Step Form Validation

```csharp
// Step 1: Basic Information
public class Step1ValidationProfile : ValidationProfile<OrderForm>
{
    public override void Configure(ExpressValidatorBuilder<OrderForm> builder)
    {
        builder.AddProperty(o => o.CustomerName)
               .WithValidation(v => v.NotEmpty());
        
        builder.AddProperty(o => o.Email)
               .WithValidation(v => v.NotEmpty().EmailAddress());
    }
}

// Step 2: Shipping Information
public class Step2ValidationProfile : ValidationProfile<OrderForm>
{
    public override void Configure(ExpressValidatorBuilder<OrderForm> builder)
    {
        builder.AddProperty(o => o.ShippingAddress)
               .WithValidation(v => v.NotEmpty());
        
        builder.AddProperty(o => o.City)
               .WithValidation(v => v.NotEmpty());
        
        builder.AddProperty(o => o.ZipCode)
               .WithValidation(v => v.Matches(@"^\d{5}(-\d{4})?$"));
    }
}

// Step 3: Payment Information
public class Step3ValidationProfile : ValidationProfile<OrderForm>
{
    public override void Configure(ExpressValidatorBuilder<OrderForm> builder)
    {
        builder.AddProperty(o => o.CardNumber)
               .WithValidation(v => v.CreditCard());
        
        builder.AddProperty(o => o.CVV)
               .WithValidation(v => v.Matches(@"^\d{3,4}$"));
    }
}

// Final validation combines all steps
public static class OrderFormValidatorFactory
{
    public static IExpressValidator<OrderForm> ForStep(int step)
    {
        var builder = new ExpressValidatorBuilder<OrderForm>();

        if (step >= 1) builder.ApplyProfile(new Step1ValidationProfile());
        if (step >= 2) builder.ApplyProfile(new Step2ValidationProfile());
        if (step >= 3) builder.ApplyProfile(new Step3ValidationProfile());

        return builder.Build();
    }

    public static IExpressValidator<OrderForm> Complete()
    {
        return new ExpressValidatorBuilder<OrderForm>()
            .ApplyProfile(new Step1ValidationProfile())
            .ApplyProfile(new Step2ValidationProfile())
            .ApplyProfile(new Step3ValidationProfile())
            .Build();
    }
}
```

### Scenario 3: Environment-Specific Validation

```csharp
public class DevelopmentValidationProfile : ValidationProfile<ApplicationConfig, EnvironmentOptions>
{
    public override void Configure(ExpressValidatorBuilder<ApplicationConfig, EnvironmentOptions> builder)
    {
        builder.AddProperty(c => c.DatabaseConnection)
               .WithValidation((opts, v) =>
               {
                   if (opts.Environment == "Development")
                   {
                       // Lenient in development
                       return v.NotEmpty();
                   }
                   else
                   {
                       // Strict in production
                       return v.NotEmpty()
                               .Must(conn => conn.Contains("Encrypt=True"))
                               .WithMessage("Production connections must use encryption");
                   }
               });

        builder.AddProperty(c => c.ApiKey)
               .WithValidation((opts, v) =>
               {
                   if (opts.Environment == "Development")
                   {
                       // Allow test keys in development
                       return v.NotEmpty();
                   }
                   else
                   {
                       // Require secure keys in production
                       return v.NotEmpty()
                               .MinimumLength(32)
                               .Must(key => !key.Contains("test"))
                               .WithMessage("Test API keys not allowed in production");
                   }
               });
    }
}
```

---

## Summary

Validation profiles provide a powerful way to organize and reuse validation logic in ExpressValidator:

- **Simple Profiles**: For straightforward, reusable validation rules
- **Parameterized Profiles**: For configurable validation based on runtime conditions
- **Profile Composition**: Combine multiple profiles for complex validation scenarios
- **Context-Aware Validation**: Apply different profiles based on application state
- **Testable**: Profiles can be easily unit tested in isolation

Choose the pattern that best fits your needs, and don't hesitate to combine approaches for maximum flexibility!

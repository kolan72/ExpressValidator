# Validation Profiles

Validation profiles provide a way to encapsulate and reuse validation rules across your application. By inheriting from `ValidationProfile<T>` or `ValidationProfile<T, TOptions>`, you can organize related validation logic into cohesive, testable units.

## Benefits of Using Validation Profiles

- **Reusability**: Define validation rules once and reuse them across multiple places in your application
- **Organization**: Group related validation logic together for better maintainability
- **Testability**: Profiles can be unit tested independently from the objects they validate
- **Composition**: Combine multiple profiles or add additional rules after applying a profile
- **Separation of Concerns**: Keep validation logic separate from business logic and data models

## Basic Usage

### Creating a Simple Validation Profile

```csharp
public class PersonValidationProfile : ValidationProfile<Person>
{
    public override void Configure(ExpressValidatorBuilder<Person> builder)
    {
        builder.AddProperty(p => p.FirstName)
               .WithValidation(v => v.NotEmpty()
                                    .MaximumLength(50));

        builder.AddProperty(p => p.LastName)
               .WithValidation(v => v.NotEmpty()
                                    .MaximumLength(50));

        builder.AddProperty(p => p.Age)
               .WithValidation(v => v.GreaterThan(0)
                                    .LessThan(150));

        builder.AddProperty(p => p.Email)
               .WithValidation(v => v.EmailAddress());
    }
}
```

### Using a Validation Profile

There are three main ways to use validation profiles:

#### 1. Using `ExpressValidator.ForProfile()`

The simplest approach - create a validator directly from a profile:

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

#### 2. Using Extension Method on Builder

Apply a profile to an existing builder to combine with additional rules:

```csharp
var validator = new ExpressValidatorBuilder<Person>()
    .ApplyProfile(new PersonValidationProfile())
    // Add additional validation rules after the profile
    .AddProperty(p => p.PhoneNumber)
    .WithValidation(v => v.Matches(@"^\d{3}-\d{3}-\d{4}$"))
    .Build();

var result = validator.Validate(person);
```

#### 3. Manual Configuration

Directly call the profile's `Configure` method:

```csharp
var builder = new ExpressValidatorBuilder<Person>();
var profile = new PersonValidationProfile();
profile.Configure(builder);

// Add more rules if needed
builder.AddProperty(p => p.Country)
       .WithValidation(v => v.NotEmpty());

var validator = builder.Build();
var result = validator.Validate(person);
```

## Parameterized Validation Profiles

For scenarios where validation rules need to be configurable based on runtime options, use `ValidationProfile<T, TOptions>`.

### Creating a Parameterized Profile

```csharp
public class PersonValidationOptions
{
    public int MaxNameLength { get; set; } = 50;
    public int MinAge { get; set; } = 0;
    public int MaxAge { get; set; } = 150;
    public bool RequireEmail { get; set; } = true;
}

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
                   var validator = v;
                   if (opts.RequireEmail)
                   {
                       validator = validator.NotEmpty();
                   }
                   return validator.EmailAddress();
               });
    }
}
```

### Using a Parameterized Profile

```csharp
var profile = new ConfigurablePersonValidationProfile();
var options = new PersonValidationOptions
{
    MaxNameLength = 100,
    MinAge = 18,
    MaxAge = 65,
    RequireEmail = true
};

var validator = ExpressValidator.ForProfile(profile).Build(options);
var result = validator.Validate(person);
```

### Reusing the Builder with Different Options

One of the key benefits of parameterized profiles is the ability to reuse the same builder with different options:

```csharp
var profile = new ConfigurablePersonValidationProfile();
var builder = ExpressValidator.ForProfile(profile);

// Validate with strict rules
var strictOptions = new PersonValidationOptions
{
    MaxNameLength = 50,
    MinAge = 21,
    MaxAge = 65,
    RequireEmail = true
};

var strictValidator = builder.Build(strictOptions);
var strictResult = strictValidator.Validate(person);

// Validate with lenient rules
var lenientOptions = new PersonValidationOptions
{
    MaxNameLength = 200,
    MinAge = 0,
    MaxAge = 150,
    RequireEmail = false
};

var lenientValidator = builder.Build(lenientOptions);
var lenientResult = lenientValidator.Validate(person);
```

## Advanced Scenarios

### Composing Multiple Profiles

You can combine multiple profiles to build complex validation logic:

```csharp
public class AddressValidationProfile : ValidationProfile<Person>
{
    public override void Configure(ExpressValidatorBuilder<Person> builder)
    {
        builder.AddProperty(p => p.Street)
               .WithValidation(v => v.NotEmpty());

        builder.AddProperty(p => p.City)
               .WithValidation(v => v.NotEmpty());

        builder.AddProperty(p => p.ZipCode)
               .WithValidation(v => v.Matches(@"^\d{5}(-\d{4})?$"));
    }
}

// Combine multiple profiles
var validator = new ExpressValidatorBuilder<Person>()
    .ApplyProfile(new PersonValidationProfile())
    .ApplyProfile(new AddressValidationProfile())
    .Build();
```

### Conditional Profile Application

Apply profiles based on runtime conditions:

```csharp
var builder = new ExpressValidatorBuilder<Person>();

// Always apply basic validation
builder.ApplyProfile(new PersonValidationProfile());

// Conditionally apply additional validation
if (requireAddressValidation)
{
    builder.ApplyProfile(new AddressValidationProfile());
}

if (requireEmploymentValidation)
{
    builder.ApplyProfile(new EmploymentValidationProfile());
}

var validator = builder.Build();
```

### Validation Mode Control

You can specify the validation mode when using profiles:

```csharp
// Stop on first failure
var validator = ExpressValidator.ForProfile(
    new PersonValidationProfile(), 
    OnFirstPropertyValidatorFailed.Break
).Build();

// Continue validating all properties
var validator = ExpressValidator.ForProfile(
    new PersonValidationProfile(), 
    OnFirstPropertyValidatorFailed.Continue
).Build();
```

## Testing Validation Profiles

Validation profiles are easy to unit test:

```csharp
[Fact]
public void PersonValidationProfile_Should_Reject_Empty_FirstName()
{
    // Arrange
    var profile = new PersonValidationProfile();
    var validator = ExpressValidator.ForProfile(profile).Build();
    var person = new Person { FirstName = "", LastName = "Doe", Age = 30, Email = "test@example.com" };

    // Act
    var result = validator.Validate(person);

    // Assert
    Assert.False(result.IsValid);
    Assert.Contains(result.Errors, e => e.PropertyName == nameof(Person.FirstName));
}

[Theory]
[InlineData(-1)]
[InlineData(0)]
[InlineData(151)]
public void PersonValidationProfile_Should_Reject_Invalid_Age(int age)
{
    // Arrange
    var profile = new PersonValidationProfile();
    var validator = ExpressValidator.ForProfile(profile).Build();
    var person = new Person { FirstName = "John", LastName = "Doe", Age = age, Email = "test@example.com" };

    // Act
    var result = validator.Validate(person);

    // Assert
    Assert.False(result.IsValid);
    Assert.Contains(result.Errors, e => e.PropertyName == nameof(Person.Age));
}
```

## Best Practices

1. **Keep Profiles Focused**: Each profile should have a single responsibility. Create separate profiles for different validation contexts (e.g., `CreatePersonProfile`, `UpdatePersonProfile`).

2. **Use Parameterized Profiles for Configurability**: When validation rules need to change based on configuration or context, use `ValidationProfile<T, TOptions>`.

3. **Compose Over Inheritance**: Prefer applying multiple small profiles over creating complex inheritance hierarchies.

4. **Document Profile Intent**: Use XML comments to document what each profile validates and when it should be used.

5. **Test Independently**: Write unit tests for each profile to ensure validation rules work correctly in isolation.

6. **Consider Naming Conventions**: Use descriptive names that indicate the validation context, e.g., `UserRegistrationValidationProfile`, `OrderCheckoutValidationProfile`.

## Comparison: Profiles vs Inline Configuration

| Aspect | Validation Profiles | Inline Configuration |
|--------|-------------------|---------------------|
| **Reusability** | High - Define once, use many times | Low - Rules must be repeated |
| **Testability** | High - Can be tested independently | Medium - Must test through usage |
| **Organization** | Excellent - Encapsulates related rules | Fair - Rules scattered in code |
| **Flexibility** | Good - Can be composed and extended | Excellent - Direct control |
| **Learning Curve** | Slightly higher - Additional abstraction | Lower - Straightforward API |
| **Best For** | Complex, reusable validation scenarios | Simple, one-off validations |

## See Also

- [Getting Started](getting-started.md)
- [Basic Validation](basic-validation.md)
- [Options-Based Validation](options-validation.md)

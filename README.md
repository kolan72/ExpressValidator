# ExpressValidator

ExpressValidator is a library that provides the ability to validate objects using the `FluentValidation` library, but without object inheritance from `AbstractValidator`.  

![ExpressValidator](ExpressValidator.png)

| Lib    | NuGet    | README | CHANGELOG |
| --------| -------- | ------- |------- |
| ExpressValidator | [![nuget](https://img.shields.io/nuget/v/ExpressValidator?style=plastic)](https://www.nuget.org/packages/ExpressValidator/)   |  [README](README.md)    |  [CHANGELOG](CHANGELOG.md)    |
|ExpressValidator.Extensions.DependencyInjection |[![nuget](https://img.shields.io/nuget/v/ExpressValidator.Extensions.DependencyInjection?style=plastic&labelColor=lightblue&color=blue)](https://www.nuget.org/packages/ExpressValidator.Extensions.DependencyInjection) | [README](/src/ExpressValidator.Extensions.DependencyInjection/README.md)    | [CHANGELOG](/src/ExpressValidator.Extensions.DependencyInjection/CHANGELOG.md)    |    



## ⚡ Key Features

- Easy on-the-fly creation of object validator class called `ExpressValidator` by using `ExpressValidator.For<T>()`.
- Reusable validation rule sets with `ValidationProfile<T>` and profile-aware builder and factory APIs.
- Possibility to dynamically change the parameters of the `FluentValidation` validators (since _version_ 0.0.21).
- Supports adding a property or field for validation via `AddProperty`, `AddField`, or the unified `AddMember` method.
- Supports validation of values supplied by `Func` delegates via the `AddFunc` method.
- Supports validation of indexed properties.
- Composition-based property validation with `SetExpressValidator` — define complex property validators inline without inheriting from `PropertyValidator`.
- Built-in `null` tolerance - `null` root instances fail validation instead of throwing exceptions.
- Quick and easy validation with `QuickValidator`, with robust support for `null` values.
- Supports asynchronous validation.
- Targets .NET Standard 2.0+

## 📜 Documentation

> See the [API documentation](https://www.tmfexplorer.com/ExpressValidator/api/ExpressValidator.html) for reference.
>
> Learn more on [DeepWiki](https://deepwiki.com/kolan72/ExpressValidator/2-core-library-%28expressvalidator%29).


## 🚀 Quick Start

```csharp
//Class we want to validate
public class ObjToValidate
{
	public int I { get; set; }
	public string S { get; set; }
	public string _sField;
	public int PercentValue1 { get; set; }
	public int PercentValue2 { get; set; }
}

var result = ExpressValidator.For<ObjToValidate>()
				//Choose property to validate
				.AddProperty(o => o.I)
				//Usual FluentValidation rules here
				.WithValidation(rbo => rbo.GreaterThan(0))
				//Choose other property
				.AddProperty(o => o.S)
				//And set rules again
				.WithValidation(rbo => rbo.MaximumLength(1))
				//Choose field to validate
				.AddField(o => o._sField)
				//And set rules for the field
				.WithValidation(rbo => rbo.MinimumLength(1))
				//Add the Func that returns sum of percentage properties for validation
				.AddFunc(o => o.PercentValue1 + o.PercentValue2, "percentSum")
				//And set rules for the sum of percentages
				.WithValidation(rbo => rbo.InclusiveBetween(0, 100))
				//And finally validate the object
				.Validate(new ObjToValidate() { I = i, S = s, PercentValue1 = pv1, PercentValue2 = pv2 });
if(!result.IsValid)
{
    //As usual with validation result...
}
```

To build a validator once and validate many objects with it, use `ExpressValidatorBuilder` directly:
```csharp
var validator = new ExpressValidatorBuilder<ObjToValidate>()
				.AddProperty(o => o.I)
				.WithValidation(rbo => rbo.GreaterThan(0))
				//IExpressValidator<ObjToValidate> after calling the Build method
				.Build();
var result = validator.Validate(new ObjToValidate() { I = i });
```

## 🧩 Reusable Rules with Validation Profiles

Derive from `ValidationProfile<T>` to define a named, reusable set of rules. A profile configures a builder; it is not a built validator.

```csharp
public sealed class ObjToValidateProfile : ValidationProfile<ObjToValidate>
{
	public override void Configure(ExpressValidatorBuilder<ObjToValidate> builder)
		=> builder
			.AddProperty(o => o.I)
			.WithValidation(r => r.GreaterThan(0))
			.AddProperty(o => o.S)
			.WithValidation(r => r.NotEmpty());
}

// Configure and validate using the factory API.
var result = ExpressValidator
	.For<ObjToValidate>(new ObjToValidateProfile())
	.Validate(objToValidate);

// Or build once and validate many objects.
var validator = new ExpressValidatorBuilder<ObjToValidate>()
	.AddProfile(new ObjToValidateProfile())
	.Build();
var anotherResult = validator.Validate(objToValidate);
```

To preserve a specific failure policy, pass the validation mode before the profile:

```csharp
var result = ExpressValidator
	.For<ObjToValidate>(OnFirstPropertyValidatorFailed.Break, new ObjToValidateProfile())
	.Validate(objToValidate);
```

Multiple profiles can be applied to the same builder and combined with local rules. Rules are added in call order. Applying the same profile more than once also adds its rules more than once.

### Using `AddMember`

`AddMember` accepts either a property or a field expression, so you don't need to choose between `AddProperty` and `AddField` at the call site:

```csharp
// Works for both properties and fields interchangeably.
var result = new ExpressValidatorBuilder<ObjToValidate>()
				.AddMember(o => o.I)
				.WithValidation(rbo => rbo.GreaterThan(0))
				.AddMember(o => o._sField)
				.WithValidation(rbo => rbo.MinimumLength(1))
				.Build()
				.Validate(new ObjToValidate() { I = i, _sField = sf });
if(!result.IsValid)
{
    //As usual with validation result...
}
```

Passing an expression that is not a property or field access (e.g. a method call) throws `ArgumentException`.

## 💡 Asynchronous Validation

If you want to add asynchronous FluentValidation rules such as `MustAsync` or `CustomAsync`, the recommended approach is to use the `WithAsyncValidation` method:
```csharp
//Checking if a user ID is already in use using an external web API:
var result = await new ExpressValidatorBuilder<Customer>()
			.AddProperty(o => o.CustomerId)
			.WithAsyncValidation(o => o.MustAsync(async (id, cancellation) =>

				!await apiClient.IdExistsAsync(id, cancellation)))

			.Build()
			.ValidateAsync(customer);
```
Once you've used this method at least once within the `ExpressValidatorBuilder`, you must call the `ValidateAsync` method on the resulting `ExpressValidator`.

Calling `Validate` instead will result in an `InvalidOperationException`.

Note: You can still use the `WithValidation` method for asynchronous rules, but in that case, ensure you call only `ValidateAsync`; otherwise, FluentValidation will throw an `AsyncValidatorInvokedSynchronouslyException`.

As with FluentValidation itself, you can safely call `ValidateAsync` when both synchronous and asynchronous rules are present.

## ⚙️ Modifying FluentValidation Validator Parameters Using Options

To dynamically change the parameters of the `FluentValidation` validators:  

1. Create an options object that contains the parameters of validators.  
2. Configure the `ExpressValidatorBuilder<TObj, TOptions>` builder using the options object.  
3. Pass the options to the builder's `Build` method.
4. Created `IExpressValidator<TObj>` validator will validate an a `TObj` object using parameters from the options object.

To validate an object with different parameters, simply rebuild the validator using the same builder with the different options.  

See example below.  
```csharp
//Object with options
var objToValidateOptions = new ObjToValidateOptions()
			{
				IGreaterThanValue = 0,
				SMaximumLengthValue = 1,
				SFieldMaximumLengthValue = 1,
				PercentSumMinValue = 0,
				PercentSumMaxValue = 100,
			};


var builder = new ExpressValidatorBuilder<ObjToValidate, ObjToValidateOptions>()
			.AddProperty(o => o.I)
			//Get Greater Than validator parameter from options
			.WithValidation((to, p) => p.GreaterThan(to.IGreaterThanValue))
			.AddProperty(o => o.S)
			//Get MaxLength validator parameter from options
			.WithValidation((to, p)=> p.MaximumLength(to.SMaximumLengthValue))
			.AddField(o => o._sField)
			//Get MaxLength validator parameter from options for field
			.WithValidation((to, f) => f.MaximumLength(to.SFieldMaximumLengthValue))
			.AddFunc(o => o.PercentValue1 + o.PercentValue2, "percentSum")
			//Get InclusiveBetween validator parameters from options
			.WithValidation((to, f) => f.InclusiveBetween(to.PercentSumMinValue, to.PercentSumMaxValue));

//ValidationResult with parameters from objToValidateOptions
var result = builder	
			//Pass options in the Build method
			.Build(objToValidateOptions)
			.Validate(new ObjToValidate() { I = i, S = s, _sField = sf, PercentValue1 = pv1, PercentValue2 = pv2 });
				
if(!result.IsValid)
{
...
}		

var objToValidateOptions2 = new ObjToValidateOptions() {...};

var result2 = builder	
			//Pass other options in the Build method
			.Build(objToValidateOptions2)
			.Validate(new ObjToValidate() { I = i, S = s, _sField = sf, PercentValue1 = pv1, PercentValue2 = pv2 });

//Check IsValid after rebuild
if(!result2.IsValid)
{
...
}
```

## ⏩ Quick Validation

Quick validation is convenient for primitive types or types without properties/fields (here, 'quick' refers to usability, not performance). Simply call `QuickValidator.Validate` on the object with a preconfigured rule:

```csharp
var value = 5;
// result.IsValid == false
// result.Errors[0].PropertyName == "value"
var result = QuickValidator.Validate(
	value,
	(opt) => opt.GreaterThan(10),
	nameof(value));
```

For complex types, use FluentValidation's `ChildRules` method:

```csharp
var obj = new ObjToValidate() { I = -1, PercentValue1 = 101 };
// result.IsValid == false
// result.Errors.Count == 2
// result.Errors[0].PropertyName == "obj.I"; result.Errors[1].PropertyName == "obj.PercentValue1"
var result = QuickValidator.Validate(
	obj,
	(opt) =>
		opt
		.ChildRules((v) => v.RuleFor(o => o.I).GreaterThan(0))
		.ChildRules((v) => v.RuleFor(o => o.PercentValue1).InclusiveBetween(0, 100)),
	nameof(obj));
```
The `QuickValidator` also provides a `ValidateAsync` method for asynchronous validation.  
It is also tolerant of `null` values, i.e., it avoids exceptions when the input is null.

## Composition-Based Property Validation with SetExpressValidator

ExpressValidator provides the `SetExpressValidator` extension method for `IRuleBuilder<T, TProperty>`, enabling composition-based property validation **instead of requiring inheritance from `PropertyValidator`**.

### Why Use SetExpressValidator?

In FluentValidation, creating custom property validators requires inheriting from `PropertyValidator<T, TProperty>` and implementing validation logic in a separate class. With `SetExpressValidator`, you can define complex property validation rules inline using the familiar `ExpressValidatorBuilder` API, avoiding the need for inheritance.

### Key Benefits

- **No inheritance required** - Define validators inline without creating separate `PropertyValidator` classes
- **Composition over inheritance** - Build complex validators by composing existing rules
- **Configurable validation** - Use options to parameterize validation rules
- **Custom error messages** - Define message templates with dynamic arguments
- **Seamless integration** - Works naturally with FluentValidation's `RuleFor` syntax

### Example: Validating Complex Properties

```csharp
public class CatPerson
{
    public IList<Cat> Cats { get; set; } = new List<Cat>();
    public int Id { get; set; } = 20;
}

public class Cat {...}

public class CatsOptions
{
    public int CatsCount { get; set; }
    public int MinimumCats { get; set; }
}

public class CatPersonValidator : AbstractValidator<CatPerson>
{
    public CatPersonValidator()
    {
        // Validate the Cats collection's Count property using SetExpressValidator
        RuleFor(person => person.Cats)
            .SetExpressValidator(
                builder => builder
                    .Configure(b =>
                        b.AddProperty(p => p.Count)
                            .WithValidation((options, prop) =>
                                prop.LessThan(options.CatsCount)
                                    .GreaterThanOrEqualTo(options.MinimumCats)))
                    .WithMessageTemplate((ctx, value, result) =>
                        "{PropertyName} must contain fewer than {MaxElements} items " +
                        "and greater than or equal {MinElements} items.")
                    .WithTemplateArgument("MaxElements", o => o.CatsCount)
                    .WithTemplateArgument("MinElements", o => o.MinimumCats),
                new CatsOptions { CatsCount = 14, MinimumCats = 1 });

        // Validate Id using a simple inline validator
        RuleFor(person => person.Id)
            .SetExpressValidator(
                config => config.Configure(b =>
                    b.AddFunc(id => id, "Id")
                        .WithValidation((maxValue, prop) =>
                            prop.LessThan(maxValue))),
                1);
    }
}

// Usage
var validator = new CatPersonValidator();
var person = new CatPerson 
{ 
    Cats = new List<Cat> { new Cat(), new Cat() }, 
    Id = 0 
};

var result = validator.Validate(person);
// result.IsValid == true
```

The `{...}` placeholders in the message template are supplied by `WithTemplateArgument`: each call registers a value computed from `CatsOptions` under a placeholder name that FluentValidation substitutes when the message is rendered — above, the argument named `MaxElements` supplies the `{MaxElements}` placeholder from `o => o.CatsCount`.

The same rule can use the expression overload of `WithTemplateArgument`, which derives the placeholder name from the member itself:

```csharp
RuleFor(person => person.Cats)
    .SetExpressValidator(
        builder => builder
            .Configure(b =>
                b.AddProperty(p => p.Count)
                    .WithValidation((options, prop) =>
                        prop.LessThan(options.CatsCount)
                            .GreaterThanOrEqualTo(options.MinimumCats)))
            .WithMessageTemplate((ctx, value, result) =>
                "{PropertyName} must contain fewer than {CatsCount} items " +
                "and greater than or equal {MinimumCats} items.")
            .WithTemplateArgument(o => o.CatsCount)
            .WithTemplateArgument(o => o.MinimumCats),
        new CatsOptions { CatsCount = 14, MinimumCats = 1 });
```

Here `o => o.CatsCount` registers the argument as `{CatsCount}` and `o => o.MinimumCats` as `{MinimumCats}`, so no string names can fall out of sync with the template. When the placeholder must be named differently from the member (e.g. `{MaxElements}` for `o => o.CatsCount`), use the string overload as in the example above.

### Comparison with FluentValidation's Approach

**Traditional FluentValidation (requires inheritance):**
```csharp
// Separate class required
public class CatsCountValidator : PropertyValidator<CatPerson, IList<Cat>>
{
    private readonly CatsOptions _options;
    
    public CatsCountValidator(CatsOptions options)
    {
        _options = options;
    }
    
    public override bool IsValid(ValidationContext<CatPerson> context, IList<Cat> value)
    {
        // Manual validation logic
        return value.Count < _options.CatsCount && 
               value.Count >= _options.MinimumCats;
    }
    
    // Manual error message handling
}

// Usage in validator
RuleFor(p => p.Cats).SetValidator(new CatsCountValidator(options));
```

**ExpressValidator's SetExpressValidator (no inheritance):**
```csharp
// Inline definition - no separate class needed
RuleFor(person => person.Cats)
    .SetExpressValidator(
        builder => builder.Configure(b =>
            b.AddProperty(p => p.Count)
                .WithValidation((o, p) => 
                    p.LessThan(o.CatsCount)
                     .GreaterThanOrEqualTo(o.MinimumCats))),
        new CatsOptions { CatsCount = 14, MinimumCats = 1 });
```

### Advanced Features

**Custom Message Templates:**
```csharp
.WithMessageTemplate((context, value, validationResult) =>
    $"Custom error for {context.DisplayName}: {validationResult.Errors.Count} errors")
```

**Template Arguments:**
```csharp
.WithTemplateArgument("MaxValue", options => options.MaxValue)
.WithTemplateArgument("MinValue", options => options.MinValue)
```
The argument name can also be inferred from the options member — the placeholder name equals the member name:
```csharp
.WithTemplateArgument(options => options.MaxValue)   // {MaxValue}
.WithTemplateArgument(options => options.MinValue)   // {MinValue}
```
Use the string overload when the placeholder must differ from the member name (e.g. `{MaxValue}` for `o => o.Limit`).

**Multiple Property Validation:**
```csharp
builder.Configure(b => b
    .AddProperty(obj => obj.Property1)
        .WithValidation((opts, prop) => prop.NotEmpty())
    .AddProperty(obj => obj.Property2)
        .WithValidation((opts, prop) => prop.MaximumLength(opts.MaxLength)))
```

## 🧩 Nuances Of Using The Library

For `ExpressValidatorBuilder` methods (`AddFunc`, `AddProperty`, `AddField`, and `AddMember`), the overridden property name (set via `FluentValidation`'s `OverridePropertyName` method in `With(Async)Validation`) takes precedence over the property name passed as a string or via `Expression` in `AddFunc`/`AddProperty`/`AddField`/`AddMember`.  
For example, for the `ObjToValidate` object from the 'Quick Start' chapter, `result.Errors[0].PropertyName` will equal "percentSum" (the property name overridden in the validation rule):
```csharp
// result.Errors[0].PropertyName == "percentSum"
var result = new ExpressValidatorBuilder<ObjToValidate>()
		.AddFunc(o => o.PercentValue1 + o.PercentValue2, "sum")
		.WithValidation((o) => o.InclusiveBetween(0, 100)
			.OverridePropertyName("percentSum"))
		.BuildAndValidate(new ObjToValidate() { PercentValue1 = 200});
```

## ❌ Drawbacks

- Non-canonical way of using of FluentValidation.
- Behind the scenes, there is a subclass of `AbstractValidator` for each validated property, rather than one for the whole object.
- Workaround for validating a property with a null value.
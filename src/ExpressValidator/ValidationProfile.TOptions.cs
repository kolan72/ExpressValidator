namespace ExpressValidator
{
	/// <summary>
	/// Base class for defining reusable validation rules for objects of type <typeparamref name="T"/>
	/// with configurable options of type <typeparamref name="TOptions"/>.
	/// Inherit from this class to encapsulate parameterized validation configuration logic that can be applied
	/// via <see cref="ExpressValidator.ForProfile{T, TOptions}(ValidationProfile{T, TOptions})"/> or
	/// <see cref="ExpressValidatorProfileExtensions.ApplyProfile{T, TOptions}(IExpressValidatorBuilder{T, TOptions}, ValidationProfile{T, TOptions})"/>.
	/// </summary>
	/// <typeparam name="T">The type of object to validate.</typeparam>
	/// <typeparam name="TOptions">The type of options used for parameterized validation rules.</typeparam>
	/// <example>
	/// <code>
	/// public class PersonValidationProfile : ValidationProfile&lt;Person, PersonValidationOptions&gt;
	/// {
	///     public override void Configure(ExpressValidatorBuilder&lt;Person, PersonValidationOptions&gt; builder)
	///     {
	///         builder.AddProperty(p => p.Name)
	///                .WithValidation((opts, v) => v.NotEmpty().MaximumLength(opts.MaxNameLength));
	///         builder.AddProperty(p => p.Age)
	///                .WithValidation((opts, v) => v.GreaterThan(opts.MinAge).LessThan(opts.MaxAge));
	///     }
	/// }
	/// 
	/// // Usage:
	/// var options = new PersonValidationOptions { MaxNameLength = 100, MinAge = 0, MaxAge = 120 };
	/// var validator = ExpressValidator.ForProfile(new PersonValidationProfile()).Build(options);
	/// var result = validator.Validate(person);
	/// </code>
	/// </example>
#pragma warning disable S1694 // An abstract class should have both abstract and concrete methods
	public abstract class ValidationProfile<T, TOptions>
#pragma warning restore S1694 // An abstract class should have both abstract and concrete methods
	{
		/// <summary>
		/// When overridden in a derived class, configures validation rules for objects of type <typeparamref name="T"/>
		/// using options of type <typeparamref name="TOptions"/>.
		/// </summary>
		/// <param name="builder">The builder to configure with parameterized validation rules.</param>
		public abstract void Configure(ExpressValidatorBuilder<T, TOptions> builder);

		/// <summary>
		/// Applies this profile's configuration to the specified builder and returns the builder.
		/// This method is used internally by the fluent API and profile extension methods.
		/// </summary>
		/// <param name="builder">The builder to configure.</param>
		/// <returns>The configured builder.</returns>
		internal ExpressValidatorBuilder<T, TOptions> ApplyTo(ExpressValidatorBuilder<T, TOptions> builder)
		{
			Configure(builder);
			return builder;
		}
	}
}

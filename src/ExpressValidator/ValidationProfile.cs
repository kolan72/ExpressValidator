namespace ExpressValidator
{
	/// <summary>
	/// Base class for defining reusable validation rules for objects of type <typeparamref name="T"/>.
	/// Inherit from this class to encapsulate validation configuration logic that can be applied
	/// via <see cref="ExpressValidator.ForProfile{T}(ValidationProfile{T})"/> or
	/// <see cref="ExpressValidatorProfileExtensions.ApplyProfile{T}(IExpressValidatorBuilder{T}, ValidationProfile{T})"/>.
	/// </summary>
	/// <typeparam name="T">The type of object to validate.</typeparam>
	/// <example>
	/// <code>
	/// public class PersonValidationProfile : ValidationProfile&lt;Person&gt;
	/// {
	///     public override void Configure(ExpressValidatorBuilder&lt;Person&gt; builder)
	///     {
	///         builder.AddProperty(p => p.Name)
	///                .WithValidation(v => v.NotEmpty().MaximumLength(100));
	///         builder.AddProperty(p => p.Age)
	///                .WithValidation(v => v.GreaterThan(0).LessThan(120));
	///     }
	/// }
	/// 
	/// // Usage:
	/// var validator = ExpressValidator.ForProfile(new PersonValidationProfile()).Build();
	/// var result = validator.Validate(person);
	/// </code>
	/// </example>
#pragma warning disable S1694 // An abstract class should have both abstract and concrete methods
	public abstract class ValidationProfile<T>
#pragma warning restore S1694 // An abstract class should have both abstract and concrete methods
	{
		/// <summary>
		/// When overridden in a derived class, configures validation rules for objects of type <typeparamref name="T"/>.
		/// </summary>
		/// <param name="builder">The builder to configure with validation rules.</param>
		public abstract void Configure(ExpressValidatorBuilder<T> builder);

		/// <summary>
		/// Applies this profile's configuration to the specified builder and returns the builder.
		/// This method is used internally by the fluent API and profile extension methods.
		/// </summary>
		/// <param name="builder">The builder to configure.</param>
		/// <returns>The configured builder.</returns>
		internal ExpressValidatorBuilder<T> ApplyTo(ExpressValidatorBuilder<T> builder)
		{
			Configure(builder);
			return builder;
		}
	}
}

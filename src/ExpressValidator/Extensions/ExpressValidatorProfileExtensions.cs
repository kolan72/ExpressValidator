namespace ExpressValidator
{
	/// <summary>
	/// Extension methods for applying <see cref="ValidationProfile{T}"/> and <see cref="ValidationProfile{T, TOptions}"/>
	/// to existing <see cref="IExpressValidatorBuilder{TObj}"/> instances.
	/// </summary>
	public static class ExpressValidatorProfileExtensions
	{
		/// <summary>
		/// Applies the configuration from the specified <see cref="ValidationProfile{TObj}"/> to this builder.
		/// This allows you to combine profile-based configuration with additional inline rules.
		/// </summary>
		/// <typeparam name="TObj">The type of object to validate.</typeparam>
		/// <param name="builder">The builder to apply the profile to.</param>
		/// <param name="profile">The validation profile to apply.</param>
		/// <returns>The same builder instance for method chaining.</returns>
		/// <example>
		/// <code>
		/// var validator = new ExpressValidatorBuilder&lt;Person&gt;()
		///     .ApplyProfile(new PersonValidationProfile())
		///     .AddProperty(p => p.Email) // Additional rule after profile
		///     .WithValidation(v => v.EmailAddress())
		///     .Build();
		/// </code>
		/// </example>
		public static IExpressValidatorBuilder<TObj> ApplyProfile<TObj>(
			this IExpressValidatorBuilder<TObj> builder,
			ValidationProfile<TObj> profile)
		{
			if (builder is ExpressValidatorBuilder<TObj> concreteBuilder)
			{
				profile.ApplyTo(concreteBuilder);
				return concreteBuilder;
			}

			// If it's not the concrete type, we can't apply the profile
			throw new System.InvalidOperationException(
				$"ApplyProfile can only be used with {nameof(ExpressValidatorBuilder<TObj>)}.");
		}

		/// <summary>
		/// Applies the configuration from the specified <see cref="ValidationProfile{TObj, TOptions}"/> to this builder.
		/// This allows you to combine profile-based configuration with additional inline rules for parameterized validation.
		/// </summary>
		/// <typeparam name="TObj">The type of object to validate.</typeparam>
		/// <typeparam name="TOptions">The type of options used for parameterized validation rules.</typeparam>
		/// <param name="builder">The builder to apply the profile to.</param>
		/// <param name="profile">The validation profile to apply.</param>
		/// <returns>The same builder instance for method chaining.</returns>
		/// <example>
		/// <code>
		/// var validator = new ExpressValidatorBuilder&lt;Person, PersonValidationOptions&gt;()
		///     .ApplyProfile(new PersonValidationProfile())
		///     .AddProperty(p => p.Email) // Additional rule after profile
		///     .WithValidation((opts, v) => v.EmailAddress())
		///     .Build(options);
		/// </code>
		/// </example>
		public static IExpressValidatorBuilder<TObj, TOptions> ApplyProfile<TObj, TOptions>(
			this IExpressValidatorBuilder<TObj, TOptions> builder,
			ValidationProfile<TObj, TOptions> profile)
		{
			if (builder is ExpressValidatorBuilder<TObj, TOptions> concreteBuilder)
			{
				profile.ApplyTo(concreteBuilder);
				return concreteBuilder;
			}

			// If it's not the concrete type, we can't apply the profile
			throw new System.InvalidOperationException(
				$"ApplyProfile can only be used with {nameof(ExpressValidatorBuilder<TObj, TOptions>)}.");
		}
	}
}

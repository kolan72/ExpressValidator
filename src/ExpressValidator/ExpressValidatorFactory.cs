namespace ExpressValidator
{
	/// <summary>
	///  Static entry point for creating ExpressValidator rules.
	///  Provides a fluent API: ExpressValidator.For(...).AddProperty(...).WithValidation(...).Validate(obj).
	/// </summary>
	public static class ExpressValidator
	{
		/// <summary>
		/// Creates an <see cref="IExpressValidatorRules{TObj}"/> for validating objects of type <typeparamref name="TObj"/>.
		/// </summary>
		/// <typeparam name="TObj">The type of object to validate.</typeparam>
		/// <returns>A new <see cref="IExpressValidatorRules{TObj}"/>.</returns>
		public static IExpressValidatorRules<TObj> For<TObj>()
			=> new ExpressValidatorBuilder<TObj>();

		/// <summary>
		/// Creates an <see cref="IExpressValidatorRules{TObj}"/> for validating objects of type <typeparamref name="TObj"/>
		/// with the specified validation mode.
		/// </summary>
		/// <typeparam name="TObj">The type of object to validate.</typeparam>
		/// <param name="validationMode">Specifies whether to stop or continue on the first property validation failure.</param>
		/// <returns>A new <see cref="IExpressValidatorRules{TObj}"/>.</returns>
		public static IExpressValidatorRules<TObj> For<TObj>(OnFirstPropertyValidatorFailed validationMode)
			=> new ExpressValidatorBuilder<TObj>(validationMode);

		/// <summary>
		/// Creates an <see cref="IExpressValidatorRules{TObj, TOptions}"/> for validating objects of type <typeparamref name="TObj"/>
		/// with configurable options of type <typeparamref name="TOptions"/>.
		/// </summary>
		/// <typeparam name="TObj">The type of object to validate.</typeparam>
		/// <typeparam name="TOptions">The type of options used for parameterized validation rules.</typeparam>
		/// <returns>A new <see cref="IExpressValidatorRules{TObj, TOptions}"/>.</returns>
		public static IExpressValidatorRules<TObj, TOptions> For<TObj, TOptions>()
			=> new ExpressValidatorBuilder<TObj, TOptions>();

		/// <summary>
		/// Creates an <see cref="IExpressValidatorRules{TObj, TOptions}"/> for validating objects of type <typeparamref name="TObj"/>
		/// with configurable options of type <typeparamref name="TOptions"/> and the specified validation mode.
		/// </summary>
		/// <typeparam name="TObj">The type of object to validate.</typeparam>
		/// <typeparam name="TOptions">The type of options used for parameterized validation rules.</typeparam>
		/// <param name="validationMode">Specifies whether to stop or continue on the first property validation failure.</param>
		/// <returns>A new <see cref="IExpressValidatorRules{TObj, TOptions}"/>.</returns>
		public static IExpressValidatorRules<TObj, TOptions> For<TObj, TOptions>(OnFirstPropertyValidatorFailed validationMode)
			=> new ExpressValidatorBuilder<TObj, TOptions>(validationMode);

		/// <summary>
		/// Creates an <see cref="IExpressValidatorBuilder{TObj}"/> preconfigured with the specified <see cref="ValidationProfile{TObj}"/>.
		/// This method allows you to define reusable validation rules in a profile class and apply them in a fluent manner.
		/// </summary>
		/// <typeparam name="TObj">The type of object to validate.</typeparam>
		/// <param name="profile">The validation profile containing the configuration logic.</param>
		/// <returns>A builder preconfigured with the profile's validation rules.</returns>
		/// <example>
		/// <code>
		/// var validator = ExpressValidator.ForProfile(new PersonValidationProfile()).Build();
		/// var result = validator.Validate(person);
		/// </code>
		/// </example>
		public static IExpressValidatorBuilder<TObj> ForProfile<TObj>(ValidationProfile<TObj> profile)
		{
			var builder = new ExpressValidatorBuilder<TObj>();
			profile.ApplyTo(builder);
			return builder;
		}

		/// <summary>
		/// Creates an <see cref="IExpressValidatorBuilder{TObj}"/> preconfigured with the specified <see cref="ValidationProfile{TObj}"/>
		/// and validation mode.
		/// </summary>
		/// <typeparam name="TObj">The type of object to validate.</typeparam>
		/// <param name="profile">The validation profile containing the configuration logic.</param>
		/// <param name="validationMode">Specifies whether to stop or continue on the first property validation failure.</param>
		/// <returns>A builder preconfigured with the profile's validation rules.</returns>
		public static IExpressValidatorBuilder<TObj> ForProfile<TObj>(ValidationProfile<TObj> profile, OnFirstPropertyValidatorFailed validationMode)
		{
			var builder = new ExpressValidatorBuilder<TObj>(validationMode);
			profile.ApplyTo(builder);
			return builder;
		}

		/// <summary>
		/// Creates an <see cref="IExpressValidatorBuilder{TObj, TOptions}"/> preconfigured with the specified <see cref="ValidationProfile{TObj, TOptions}"/>.
		/// This method allows you to define reusable, parameterized validation rules in a profile class and apply them in a fluent manner.
		/// </summary>
		/// <typeparam name="TObj">The type of object to validate.</typeparam>
		/// <typeparam name="TOptions">The type of options used for parameterized validation rules.</typeparam>
		/// <param name="profile">The validation profile containing the configuration logic.</param>
		/// <returns>A builder preconfigured with the profile's validation rules.</returns>
		/// <example>
		/// <code>
		/// var options = new PersonValidationOptions { MaxNameLength = 100 };
		/// var validator = ExpressValidator.ForProfile(new PersonValidationProfile()).Build(options);
		/// var result = validator.Validate(person);
		/// </code>
		/// </example>
		public static IExpressValidatorBuilder<TObj, TOptions> ForProfile<TObj, TOptions>(ValidationProfile<TObj, TOptions> profile)
		{
			var builder = new ExpressValidatorBuilder<TObj, TOptions>();
			profile.ApplyTo(builder);
			return builder;
		}

		/// <summary>
		/// Creates an <see cref="IExpressValidatorBuilder{TObj, TOptions}"/> preconfigured with the specified <see cref="ValidationProfile{TObj, TOptions}"/>
		/// and validation mode.
		/// </summary>
		/// <typeparam name="TObj">The type of object to validate.</typeparam>
		/// <typeparam name="TOptions">The type of options used for parameterized validation rules.</typeparam>
		/// <param name="profile">The validation profile containing the configuration logic.</param>
		/// <param name="validationMode">Specifies whether to stop or continue on the first property validation failure.</param>
		/// <returns>A builder preconfigured with the profile's validation rules.</returns>
		public static IExpressValidatorBuilder<TObj, TOptions> ForProfile<TObj, TOptions>(ValidationProfile<TObj, TOptions> profile, OnFirstPropertyValidatorFailed validationMode)
		{
			var builder = new ExpressValidatorBuilder<TObj, TOptions>(validationMode);
			profile.ApplyTo(builder);
			return builder;
		}
	}
}

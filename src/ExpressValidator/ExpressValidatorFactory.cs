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
		/// <param name="validationMode">Specifies whether to stop or continue on the first property validation failure. Defaults to <see cref="OnFirstPropertyValidatorFailed.Continue"/>.</param>
		/// <returns>A new <see cref="IExpressValidatorRules{TObj}"/>.</returns>
		public static IExpressValidatorRules<TObj> For<TObj>(
			OnFirstPropertyValidatorFailed validationMode = OnFirstPropertyValidatorFailed.Continue)
			=> new ExpressValidatorBuilder<TObj>(validationMode);

		/// <summary>
		/// Creates an <see cref="IExpressValidatorRules{TObj, TOptions}"/> for validating objects of type <typeparamref name="TObj"/>
		/// with configurable options of type <typeparamref name="TOptions"/>.
		/// </summary>
		/// <typeparam name="TObj">The type of object to validate.</typeparam>
		/// <typeparam name="TOptions">The type of options used for parameterized validation rules.</typeparam>
		/// <param name="validationMode">Specifies whether to stop or continue on the first property validation failure. Defaults to <see cref="OnFirstPropertyValidatorFailed.Continue"/>.</param>
		/// <returns>A new <see cref="IExpressValidatorRules{TObj, TOptions}"/>.</returns>
		public static IExpressValidatorRules<TObj, TOptions> For<TObj, TOptions>(
			OnFirstPropertyValidatorFailed validationMode = OnFirstPropertyValidatorFailed.Continue)
			=> new ExpressValidatorBuilder<TObj, TOptions>(validationMode);
	}
}

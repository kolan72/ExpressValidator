namespace ExpressValidator
{
	/// <summary>
	/// Defines a reusable set of validation rules for objects of type <typeparamref name="T"/>.
	/// </summary>
	/// <typeparam name="T">The type of object to validate.</typeparam>
#pragma warning disable S1694 // An abstract class should have both abstract and concrete methods
	public abstract class ValidationProfile<T>
#pragma warning restore S1694 // An abstract class should have both abstract and concrete methods
	{
		/// <summary>
		/// Adds this profile's validation rules to <paramref name="expressValidatorBuilder"/>.
		/// </summary>
		/// <param name="expressValidatorBuilder">The builder to configure.</param>
		/// <remarks>
		/// Profiles are configuration components, not built validators. Apply a profile once per builder unless duplicate rules are intentional.
		/// </remarks>
		public abstract void Configure(ExpressValidatorBuilder<T> expressValidatorBuilder);
	}
}

using FluentValidation;
using NUnit.Framework;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ExpressValidator.Tests.Net8
{
	[TestFixture]
	internal class ValidationProfileTests
	{
		[Test]
		public void Should_AddProfile_ConfigureRulesOnSameBuilder()
		{
			var builder = new ExpressValidatorBuilder<ObjWithTwoPublicProps>();
			var profile = new NumberProfile();

			var returnedBuilder = builder.AddProfile(profile);
			var result = builder.Build().Validate(new ObjWithTwoPublicProps { I = -1 });

			Assert.That(returnedBuilder, Is.SameAs(builder));
			Assert.That(profile.ConfigureCallCount, Is.EqualTo(1));
			Assert.That(result.IsValid, Is.False);
			Assert.That(result.Errors.Single().PropertyName, Is.EqualTo(nameof(ObjWithTwoPublicProps.I)));
		}

		[Test]
		public void Should_AddProfile_ThrowArgumentNullException_WhenProfileIsNull()
		{
			var builder = new ExpressValidatorBuilder<ObjWithTwoPublicProps>();

			var exception = Assert.Throws<ArgumentNullException>(() => builder.AddProfile(null!));

			Assert.That(exception!.ParamName, Is.EqualTo("profile"));
		}

		[Test]
		public void Should_AddProfile_PreserveProfileAndLocalRuleOrder()
		{
			var builder = new ExpressValidatorBuilder<ObjWithTwoPublicProps>();

			builder
				.AddProfile(new NumberProfile())
				.AddProfile(new TextProfile())
				.AddProperty(o => o.PercentValue1)
				.WithValidation(r => r.GreaterThan(0));

			var result = builder.Build().Validate(new ObjWithTwoPublicProps { I = -1, S = "too long" });

			Assert.That(result.Errors.Select(e => e.PropertyName), Is.EqualTo(new[]
			{
				nameof(ObjWithTwoPublicProps.I),
				nameof(ObjWithTwoPublicProps.S),
				nameof(ObjWithTwoPublicProps.PercentValue1)
			}));
		}

		[Test]
		public async Task Should_AddProfile_SupportAsyncRules()
		{
			var validator = new ExpressValidatorBuilder<ObjWithTwoPublicProps>()
				.AddProfile(new AsyncNumberProfile())
				.Build();

			var result = await validator.ValidateAsync(new ObjWithTwoPublicProps { I = -1 });

			Assert.That(result.IsValid, Is.False);
			Assert.That(result.Errors.Single().PropertyName, Is.EqualTo(nameof(ObjWithTwoPublicProps.I)));
		}

		private class NumberProfile : ValidationProfile<ObjWithTwoPublicProps>
		{
			public int ConfigureCallCount { get; private set; }

			public override void Configure(ExpressValidatorBuilder<ObjWithTwoPublicProps> expressValidatorBuilder)
			{
				ConfigureCallCount++;
				expressValidatorBuilder
					.AddProperty(o => o.I)
					.WithValidation(r => r.GreaterThan(0));
			}
		}

		private sealed class TextProfile : ValidationProfile<ObjWithTwoPublicProps>
		{
			public override void Configure(ExpressValidatorBuilder<ObjWithTwoPublicProps> expressValidatorBuilder)
				=> expressValidatorBuilder
					.AddProperty(o => o.S)
					.WithValidation(r => r.MaximumLength(3));
		}

		private sealed class AsyncNumberProfile : ValidationProfile<ObjWithTwoPublicProps>
		{
			public override void Configure(ExpressValidatorBuilder<ObjWithTwoPublicProps> expressValidatorBuilder)
				=> expressValidatorBuilder
					.AddProperty(o => o.I)
					.WithAsyncValidation(r => r.GreaterThan(0));
		}
	}
}

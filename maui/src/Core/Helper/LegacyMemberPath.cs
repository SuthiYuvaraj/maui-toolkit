using System.Diagnostics.CodeAnalysis;

namespace Syncfusion.Maui.Toolkit.Internals;

internal static class LegacyMemberPath
{
	// The trimmer substitutes false for this guard when linking the Toolkit.
	[FeatureGuard(typeof(RequiresUnreferencedCodeAttribute))]
#pragma warning disable IL4000 // The publish-time SubstituteFeatureGuards optimization replaces this getter; Roslyn only sees the untrimmed value.
	internal static bool IsSupported => true;
#pragma warning restore IL4000

	internal static NotSupportedException CreateException(string pathProperty, string selectorProperty) =>
		new($"{pathProperty} is not supported when the Toolkit is trimmed or compiled with Native AOT. Use {selectorProperty} instead.");
}

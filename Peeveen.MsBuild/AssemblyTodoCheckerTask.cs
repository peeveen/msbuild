using Microsoft.Build.Framework;

namespace Peeveen.MsBuild {
	/// <summary>
	/// Checks for TODOs in assembly properties.
	/// </summary>
	public class AssemblyTodoCheckerTask : TodoCheckerTask {
		/// <summary>
		/// Assembly title. This should always be set.
		/// </summary>
		[Required]
		public string AssemblyTitle { get; set; }

		/// <summary>
		/// Assembly product. Not required, as an assembly
		/// may not be directly related to a product.
		/// </summary>
		public string Product { get; set; }

		/// <inheritdoc/>
		public override bool Execute() {
			CheckTodo(AssemblyTitle, nameof(AssemblyTitle));
			CheckTodo(Product, nameof(Product), true);
			return !Log.HasLoggedErrors;
		}
	}
}


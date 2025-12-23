namespace Peeveen.MsBuild {
	/// <summary>
	/// Checks for TODOs in NuGet properties.
	/// </summary>
	public class NuGetPackageTodoCheckerTask : TodoCheckerTask {
		/// <summary>
		/// Package description.
		/// </summary>
		public string Description { get; set; }

		/// <inheritdoc/>
		public override bool Execute() {
			CheckTodo(Description, nameof(Description));
			return !Log.HasLoggedErrors;
		}
	}
}


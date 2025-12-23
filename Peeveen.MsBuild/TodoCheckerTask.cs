using Task = Microsoft.Build.Utilities.Task;

namespace Peeveen.MsBuild {
	/// <summary>
	/// Our TODO checker.
	/// </summary>
	public abstract class TodoCheckerTask : Task {
		private const string TodoMarker = "#TODO#";

		private static bool ContainsTodo(string str, bool optional) =>
			string.IsNullOrEmpty(str) ? !optional : str.Contains(TodoMarker);

		private bool LogError(string errorMessage) {
			Log.LogError(subcategory: null,
				errorCode: "PEEV0001",
				helpKeyword: null,
				file: BuildEngine.ProjectFileOfTaskNode,
				lineNumber: 0,
				columnNumber: 0,
				endLineNumber: 0,
				endColumnNumber: 0,
				message: errorMessage);
			return false;
		}

		internal bool CheckTodo(string propertyValue, string propertyName, bool optional = false) {
			if (!optional && string.IsNullOrWhiteSpace(propertyValue))
				return LogError($"Required property '{propertyName}' has no value.");
			if (ContainsTodo(propertyValue, optional))
				return LogError($"Property '{propertyName}' has not been set correctly. Still contains TODO value.");
			return true;
		}
	}
}
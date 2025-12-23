using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Build.Framework;
using Task = Microsoft.Build.Utilities.Task;

namespace Peeveen.MsBuild {
	/// <summary>
	/// Copies an OpenAPI specification from a URI to a local file.
	/// </summary>
	public class CodingConfigSetupTask : Task {
		private const string GitIgnoreFilename = ".gitignore";
		private const string SolutionFileMatcher = "*.sln";
		private const string UndefinedIndicator = "*Undefined*";

		/// <summary>
		/// Folder that the solution is in. This might not be set if there is no solution.
		/// </summary>
		public string SolutionFolder { get; set; }

		/// <summary>
		/// Folder that the project is in. This should always be set.
		/// </summary>
		[Required]
		public string ProjectFolder { get; set; }

		private static void StreamCopy(Stream source, FileStream destination, int bufferSize) {
			int num;
			byte[] buffer = new byte[bufferSize];
			while ((num = source.Read(buffer, 0, buffer.Length)) != 0)
				destination.Write(buffer, 0, num);
		}

		private static string FindSolutionFolder(string currentFolder) {
			// Start from the project folder and work backwards, looking for a solution or evidence of a root folder.
			var solutionFiles = Directory.GetFiles(currentFolder, SolutionFileMatcher, SearchOption.TopDirectoryOnly);
			if (solutionFiles.Length != 0)
				return currentFolder;
			if (File.Exists(Path.Combine(currentFolder, GitIgnoreFilename)))
				return currentFolder;
			var parentFolder = Directory.GetParent(currentFolder);
			if (parentFolder == null)
				return null;
			return FindSolutionFolder(parentFolder.FullName);
		}

		/// <inheritdoc/>
		public override bool Execute() {
			var thisAssembly = Assembly.GetExecutingAssembly();
			if (string.IsNullOrEmpty(SolutionFolder) || SolutionFolder.IndexOf(UndefinedIndicator, StringComparison.OrdinalIgnoreCase) != -1)
				SolutionFolder = FindSolutionFolder(ProjectFolder);
			if (!string.IsNullOrEmpty(SolutionFolder)) {
				var resourceFolder = $"{typeof(CodingConfigSetupTask).FullName}Resources";
				var resourceNames = thisAssembly.GetManifestResourceNames();
				foreach (var embeddedResourceName in resourceNames.Where(name => name.StartsWith(resourceFolder, StringComparison.InvariantCulture))) {
					var filename = embeddedResourceName.Replace($"{resourceFolder}.", string.Empty);
					var outputPath = Path.Combine(SolutionFolder, filename);
					if (!File.Exists(outputPath)) {
						var userFolderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
						var userFolderFilename = Path.Combine(userFolderPath, filename);
						if (File.Exists(userFolderFilename))
							File.Copy(userFolderFilename, outputPath);
						else
							using (var resourceStream = thisAssembly.GetManifestResourceStream(embeddedResourceName))
							using (var fileStream = File.OpenWrite(outputPath)) {
								StreamCopy(resourceStream, fileStream, 8192);
							}
					}
				}
			}
			return true;
		}
	}
}
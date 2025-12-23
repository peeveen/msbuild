using System.IO;
using FluentAssertions;

namespace Peeveen.MsBuild.Test {
	public class UnitTests {
		[Fact]
		public void TestCodingConfigSetupTask() {
			var currentFolder = Directory.GetCurrentDirectory();
			var editorConfigPath = Path.Combine(currentFolder, ".editorconfig");
			var prettierConfigPath = Path.Combine(currentFolder, ".prettierrc");
			try {
				var codingConfigSetupTask = new CodingConfigSetupTask {
					SolutionFolder = currentFolder
				};
				var result = codingConfigSetupTask.Execute();
				var editorConfigExists = File.Exists(editorConfigPath);
				var prettierConfigExists = File.Exists(prettierConfigPath);
				result.Should().Be(true);
				editorConfigExists.Should().Be(true);
				prettierConfigExists.Should().Be(true);
			} finally {
				File.Delete(editorConfigPath);
				File.Delete(prettierConfigPath);
			}
		}
	}
}

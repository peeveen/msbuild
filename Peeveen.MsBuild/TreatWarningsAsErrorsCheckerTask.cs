using Microsoft.Build.Framework;
using System;
using System.Linq;

namespace Peeveen.MsBuild {
	/// <summary>
	/// Tries to prevent lazy devs redefining TreatWarningsAsErrors (which is true by default).
	/// Fails any build with the word "release" in the configuration name if it has been set
	/// to false.
	/// </summary>
	public class TreatWarningsAsErrorsCheckerTask : TodoCheckerTask {
		private const string DoNotDisableTreatWarningsAsErrorsErrorCode = "PEEV0002";
		private const string WarningsNotAsErrorsContainsInvalidCodeErrorCode = "PEEV0003";
		private const string NoWarnContainsInvalidCodeErrorCode = "PEEV0004";
		private const string TreatWarningsAsErrorErrorMessage = "Do not EVER disable TreatWarningsAsErrors.";

		private static readonly string[] PermittedWarningsNotAsErrorsInNonRelease = new string[] { "CS1591", "S125", DoNotDisableTreatWarningsAsErrorsErrorCode };
		private static readonly string[] PermittedNoWarn = new string[] { "NU1504", "NU5104", "CA1506", "S1135", "S3925", "AD0001" };
		private static readonly char[] CodeSplitSeparators = new char[] { ';' };

		/// <summary>
		/// TreatWarningsAsErrors. We want to prevent anyone trying to get around this.
		/// </summary>
		public bool TreatWarningsAsErrors { get; set; }

		/// <summary>
		/// True if SonarScan is being run. SonarScan automatically disables TreatWarningsAsErrors.
		/// </summary>
		public bool SonarScan { get; set; }

		/// <summary>
		/// The configuration being built.
		/// </summary>
		[Required]
		public string Configuration { get; set; }

		/// <summary>
		/// Disabled warning codes. ;-separated.
		/// </summary>
		public string NoWarn { get; set; }

		/// <summary>
		/// Codes for warnings to NOT treat as errors. ;-separated.
		/// </summary>
		public string WarningsNotAsErrors { get; set; }

		/// <inheritdoc/>
		public override bool Execute() {
			bool inReleaseMode = Configuration.IndexOf("Release", StringComparison.OrdinalIgnoreCase) != -1;
			if (!TreatWarningsAsErrors && !SonarScan)
				if (inReleaseMode)
					Log.LogError(subcategory: null,
						errorCode: DoNotDisableTreatWarningsAsErrorsErrorCode,
						helpKeyword: null,
						file: BuildEngine.ProjectFileOfTaskNode,
						lineNumber: 0,
						columnNumber: 0,
						endLineNumber: 0,
						endColumnNumber: 0,
						message: TreatWarningsAsErrorErrorMessage);
				else
					Log.LogWarning(subcategory: null,
						warningCode: DoNotDisableTreatWarningsAsErrorsErrorCode,
						helpKeyword: null,
						file: BuildEngine.ProjectFileOfTaskNode,
						lineNumber: 0,
						columnNumber: 0,
						endLineNumber: 0,
						endColumnNumber: 0,
						message: TreatWarningsAsErrorErrorMessage);
			CheckPermittedCodes(WarningsNotAsErrorsContainsInvalidCodeErrorCode, WarningsNotAsErrors, nameof(WarningsNotAsErrors), PermittedWarningsNotAsErrorsInNonRelease, "Debug");
			CheckPermittedCodes(NoWarnContainsInvalidCodeErrorCode, NoWarn, nameof(NoWarn), PermittedNoWarn);
			return !Log.HasLoggedErrors;
		}

		private void CheckPermittedCodes(string errorCode, string codes, string propertyName, string[] permittedCodes, string codesPermittedInConfiguration = null) {
			codes = codes ?? string.Empty;
			bool inPermittedConfiguration = codesPermittedInConfiguration == null || Configuration.IndexOf(codesPermittedInConfiguration, StringComparison.OrdinalIgnoreCase) != -1;
			var parsedCodes = codes.Split(CodeSplitSeparators, StringSplitOptions.RemoveEmptyEntries).Select(code => code.Trim()).ToArray();
			var leftoverCodes = parsedCodes.Except(inPermittedConfiguration ? permittedCodes : Array.Empty<string>());
			foreach (var code in leftoverCodes)
				Log.LogError(subcategory: null,
					errorCode: errorCode,
					helpKeyword: null,
					file: BuildEngine.ProjectFileOfTaskNode,
					lineNumber: 0,
					columnNumber: 0,
					endLineNumber: 0,
					endColumnNumber: 0,
					message: $"Peeveen's preferred coding policy forbids code \"{code}\" from being included in <{propertyName}> property.");
		}
	}
}


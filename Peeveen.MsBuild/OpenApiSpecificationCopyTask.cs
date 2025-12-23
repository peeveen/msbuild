using System;
using System.IO;
using System.Net.Http;
using Task = Microsoft.Build.Utilities.Task;

namespace Peeveen.MsBuild {
	/// <summary>
	/// Copies an OpenAPI specification from a URI to a local file.
	/// </summary>
	public class OpenApiSpecificationCopyTask : Task {
		/// <summary>
		/// OpenAPI specification URI.
		/// </summary>
		public string OpenApiSpecificationUri { get; set; }

		/// <summary>
		/// Local path to copy the OpenAPI specification to.
		/// </summary>
		public string OpenApiSpecificationCopyTarget { get; set; }

		/// <inheritdoc/>
		public override bool Execute() {
			if (
				!string.IsNullOrEmpty(OpenApiSpecificationCopyTarget) &&
				!string.IsNullOrEmpty(OpenApiSpecificationUri) &&
				!File.Exists(OpenApiSpecificationCopyTarget)
			) {
				using (var response = new HttpClient().GetAsync(new Uri(OpenApiSpecificationUri)).Result) {
					response.EnsureSuccessStatusCode();
					using (var contentStream = response.Content.ReadAsStreamAsync().Result) {
						using (var fileStream = File.Create(OpenApiSpecificationCopyTarget)) {
							contentStream.CopyTo(fileStream);
						}
					}
				}
			}
			return true;
		}
	}
}
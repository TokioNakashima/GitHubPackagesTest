using System.ComponentModel;

namespace GitHubPackagesTest
{
	/// <summary>
	/// Represents a sample class that provides an initial value and related operations.
	/// </summary>
	/// <remarks>This class demonstrates basic usage of properties, constructors, and methods. It can be used as a
	/// template for further extension or as an example for documentation practices.</remarks>
	[Description("This class serves as a simple example for demonstrating GitHub Packages integration.")]
	public class Class1
	{
		public int InitialValue { get; }

		public static string StaticMethod() {
			return "Hello from GitHub Packages!";
		}

		public Class1(int initialValue) {
			InitialValue = initialValue;
		}

		public int InstanceMethod() {
			return InitialValue * 2;
		}
	}
}

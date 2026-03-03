using Test;

namespace Test
{
	public partial class AppShell : Shell
	{
		public AppShell()
		{
			InitializeComponent();

			// Optional: Register the FAQsPage route
			Routing.RegisterRoute("faqspage", typeof(FAQsPage));
		}
	}
}
using ConsoleMenu.Menu;
using SailClubLibrary.Models;


Console.WriteLine("Hello, World!");

AdminMenu am1 = new AdminMenu();

try
{
	am1.ShowAdminMenu();
}
catch (Exception)
{

	throw;
}

using ConsoleMenu.Menu;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using SailClubLibrary.Services;

Console.WriteLine("Hello, World!");

//IBoat b1 = new Boat("Båd","Model 1", 1999, 100,200,300,400,"1 Motor","I havnen",BoatType.MOTORBÅD);
//IBoatRepository boatRepo = new BoatRepository();
//boatRepo.AddBoat(b1);

AdminMenu am1 = new AdminMenu();

try
{
	am1.ShowAdminMenu();
}
catch (Exception)
{

	throw;
}

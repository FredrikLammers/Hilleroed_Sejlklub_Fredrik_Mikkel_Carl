using SailClubLibrary.Models;
using SailClubLibrary.Services;
using SailClubLibrary.Interfaces;
using System.Collections.Concurrent;

Boat b1 = new Boat("Lotte", "L1", 2010, 10, 20, 30, 40, BoatType.LASERJOLLE);
Boat b2 = new Boat("Gitte", "G1", 2020, 100, 200, 300, 400, BoatType.FEVA);
Repair r1 = new Repair(b1, "Ødlagt sejl", 0);
Repair r2 = new Repair(b2, "Ødlagt ror", 0);
Repair r3 = new Repair(b1, "Ødlagt motor", 0);

RepairRepository repairList = new RepairRepository();

repairList.AddRepair(r1);
repairList.AddRepair(r2);
repairList.AddRepair(r3);

Console.WriteLine();
Console.WriteLine("Tester Repair SearchRepair");
Console.WriteLine();

Repair rFound = repairList.SearchRepair(r1.No);
Console.WriteLine(rFound.ToString());

Console.WriteLine();
Console.WriteLine("Tester Repaier PrintAllRepair");
Console.WriteLine();

repairList.PrintAllRepair();

Console.WriteLine();
Console.WriteLine("Tester Repaier PrintAllRepair, after r1 is deleted");
Console.WriteLine();

//repairList.DeleteRepair(r1.No);

//repairList.PrintAllRepair();

Console.WriteLine();
Console.WriteLine("Tester Repaier PrintAllRepair, after r1 is fixed");
Console.WriteLine();

//repairList.FixBoatByNo(r1.No);

repairList.PrintAllRepair();

Console.WriteLine();
Console.WriteLine("Tester Repaier ListOfRepairsForBoatNo");
Console.WriteLine();

List<IRepair> b1Repairs = repairList.ListOfRepairsForBoatNo(b1.No);
foreach (Repair r in b1Repairs)
{
    Console.WriteLine(r.ToString());
    Console.WriteLine();
}











// Skal puttes ind i AdminMenu case 5

//using SailClubLibrary.Interfaces;
//using SailClubLibrary.Models;

//Console.WriteLine("Valg 5");
//Console.WriteLine("Indsæt bådens navn");
//string bName = Console.ReadLine();
//Console.WriteLine("Indsæt bådens type:  1. Motorbåd      2. Sejlbåd     3. Laser-jolle  4. Feva     5. Optimistjolle");
//int btype = int.Parse(Console.ReadLine());
//Console.WriteLine("Indsæt bådens model");
//string bModel = Console.ReadLine();
//Console.WriteLine("Indsæt bådens højte, i meter");
//double bHight = double.Parse(Console.ReadLine());
//Console.WriteLine("Indsæt bådens længte, i meter");
//double bLength = double.Parse(Console.ReadLine());
//Console.WriteLine("Indsæt bådens bredde, i meter");
//double bWide = double.Parse(Console.ReadLine());
//Console.WriteLine("Indsæt bådens vægt, i kg");
//double bWeight = double.Parse(Console.ReadLine());
//Console.WriteLine("Indsæt bådens bygge år");
//int bBuildYear = int.Parse(Console.ReadLine());
//string bStatus = "I haven";
//BoatType theBoatType;
//if (btype == 1)
//{
//    theBoatType = BoatType.MOTORBÅDE;
//    Console.WriteLine("Indsæt bådens oplysninger om motoren");
//    string bMotorDescription = Console.ReadLine();
//    Console.WriteLine("Hvilken brandsotf køre motoren på:   1. Benzin   2. Diesel   3. El");
//    int bFueltype = int.Parse(Console.ReadLine());
//    string bFuel = "";
//    if (bFueltype == 1) { bFuel = "Benzin"; }
//    if (bFueltype == 2) { bFuel = "Diesel"; }
//    if (bFueltype == 3) { bFuel = "El"; }
//    IBoat newBoat = new MotorBoat(bName, bModel, bBuildYear, bHight, bLength, bWide, bWeight, bStatus, theBoatType, bMotorDescription, bFuel);
//    _boatRepository.AddBoat(newBoat);
//}
//if (btype == 2)
//{
//    theBoatType = BoatType.SEJLBÅD;
//    IBoat newBoat = new SailBoat(bName, bModel, bBuildYear, bHight, bLength, bWide, bWeight, bStatus, theBoatType, 0);
//    _boatRepository.AddBoat(newBoat);
//}
//if (btype == 3)
//{
//    theBoatType = BoatType.LASERJOLLE;
//    bHight = 5.37;
//    bLength = 4.23;
//    bWide = 1.37;
//    bWeight = 59;
//    IBoat newBoat = new LaserJolle(bName, bModel, bBuildYear, bHight, bLength, bWide, bWeight, bStatus, theBoatType);
//    _boatRepository.AddBoat(newBoat);
//}
//if (btype == 4)
//{
//    theBoatType = BoatType.FEVA;
//    IBoat newBoat = new LaserJolle(bName, bModel, bBuildYear, bHight, bLength, bWide, bWeight, bStatus, theBoatType);
//    _boatRepository.AddBoat(newBoat);
//}
//if (btype == 5)
//{
//    theBoatType = BoatType.OPTIMISTJOLLE;
//    IBoat newBoat = new LaserJolle(bName, bModel, bBuildYear, bHight, bLength, bWide, bWeight, bStatus, theBoatType);
//    _boatRepository.AddBoat(newBoat);
//}

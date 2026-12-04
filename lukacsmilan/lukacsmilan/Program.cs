using lukacsmilan;

List<Videojatek> videojatek = new List<Videojatek>();
string FilePath = "..\\..\\..\\data\\videogames.csv";
StreamReader sr = new StreamReader(FilePath);
sr.ReadLine();
while (!sr.EndOfStream)
{
    string sor = sr.ReadLine();
    Videojatek v = new Videojatek(sor);
    videojatek.Add(v);
}
sr.Close();

//1.feladat:
var megszamlalas = videojatek.Count(v => v.Ertekeles > 4.5);
Console.WriteLine($"{megszamlalas} db olyan játék van aminek az értékelés nagyobb mint 4.5.");
//2.feladat:
var legtobb = videojatek.MaxBy(v => v.AktivJatekosok);
Console.WriteLine($"{legtobb.Cim} című játékkal játszanak a legtöbben.");
//3.feladat:
var eldontes = videojatek.Any(v => v.KiadasDatum.Year < 2020);
Console.WriteLine(eldontes ? "Van olyan játék amit 2020. január 1. előtt adtak ki." : "Nincs olyan játék amit 2020. január 1. előtt adtak ki.");
//4.feladat:
var atlag = videojatek.Average(v => v.Ertekeles);
Console.WriteLine($"Az összes játék értékelésének átlaga: {Math.Round(atlag,2)}");
//5.feladat:
var kivalasztas = videojatek.Single(v => v.Cim == "Cyber City 2077");
Console.WriteLine(kivalasztas);
//6.feladat:
var rpgjatekok = videojatek.FindAll(v => v.Mufaj == "RPG");
foreach(var r in rpgjatekok.OrderByDescending(r => r.KiadasDatum))
{
    Console.WriteLine($"\n{r}\n");
}
//7.feladat:
var legjobbharom = videojatek.OrderBy(v => v.Ertekeles).Take(3);
Console.WriteLine("A 3 legjobbra értékelt játék: \n");
foreach(var l in legjobbharom)
{
    Console.WriteLine($"\n{l}\n");
}
//8.feladat:
var huszonkettoesutana = videojatek.FindAll(v => v.KiadasDatum.Year >= 2022);
var atlagjatekosszam = huszonkettoesutana.Average(v => v.AktivJatekosok);
Console.WriteLine($"Átlagos aktív játékosszám a 2022-ben vagy utána kiadott játékokban: {Math.Round(atlagjatekosszam,0)}");





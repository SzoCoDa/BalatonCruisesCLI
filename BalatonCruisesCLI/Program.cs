using BalatonCruisesCLI;

List<Cruise> Utazasok = new List<Cruise>();

const string fajlut = "..\\..\\..\\data\\cruises.csv";
using StreamReader sr = new StreamReader(fajlut);
_ = sr.ReadLine();

while (!sr.EndOfStream)
{
    var darabok = sr.ReadLine().Split(';');
    Utazasok.Add(new Cruise()
    {
        Datum = DateTime.Parse(darabok[0]),
        Jarat = darabok[1],
        Kikoto = darabok[2],
        Tav_km = double.Parse(darabok[3].Replace(".", ",")),
        Ido_perc = int.Parse(darabok[4]),
        Utasok = int.Parse(darabok[5]),
        Kapitany = darabok[6]
    });
}


var osszJarat = Utazasok.Count();
Console.WriteLine($"1. feladat: Járatok száma: {osszJarat} db");

var osszUtas = Utazasok.Sum(u => u.Utasok);
Console.WriteLine($"2. feladat: Összes utas: {osszUtas} fő");

var legtobbUtasSzallitoJarat = Utazasok.MaxBy(u => u.Utasok);
Console.WriteLine($"3. feladat: A legtöbb utast szállító járat: {legtobbUtasSzallitoJarat}");

var atlagTav = Utazasok.Average(u => u.Tav_km);
Console.WriteLine($"4. feladat: Az átlagos táv: {atlagTav}");

var voltEOlyanJarat = Utazasok.Any(u => u.Ido_perc > 180);
Console.WriteLine("5. feladat: "+ (voltEOlyanJarat ? "Igen volt olyan járat, amely 180 percnél tovább tartott." : "Nem volt olyan járat, amely 180 percnél tovább tartott."));

var legalabb30kmhosszJarat = Utazasok.Where(u => u.Tav_km >= 30).OrderByDescending(u => u.Tav_km);
Console.WriteLine("6. feladat: a legalább 30 km-es járatok");
foreach (var l in legalabb30kmhosszJarat) {
    Console.WriteLine($"\t{l.Jarat}: {l.Tav_km} km");
}


var kikotonkentJarat = Utazasok.GroupBy(u => u.Kikoto).OrderByDescending(u => u.Count()).ThenBy(u => u.Key);
Console.WriteLine("7. feladat: Kikötőnként a járatok száma:");
foreach (var k in kikotonkentJarat) {
    Console.WriteLine($"\t{k.Key}: {k.Count()}db");
}

var kikotonkentOsszUtas = Utazasok.GroupBy(u => u.Kikoto).OrderByDescending(u => u.Sum(u => u.Utasok));
Console.WriteLine("8. Feladat: Kikötőnként az utasok száma:");
foreach (var k in kikotonkentOsszUtas) {
    Console.WriteLine($"\t {k.Key}: {k.Sum(k => k.Utasok)} fő");
}

var kapitanyLeghosszabbJarata = Utazasok.GroupBy(u => u.Kapitany).OrderBy(u => u.Key);
Console.WriteLine("9. feladat: Kapitányonként a leghosszabb járat: ");
foreach (var k in kapitanyLeghosszabbJarata) {
    Console.WriteLine($"\t{k.Key}: {k.MaxBy(k => k.Tav_km).Jarat } ({k.MaxBy(k => k.Tav_km).Tav_km} km)");
}
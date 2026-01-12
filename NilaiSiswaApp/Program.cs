int nilai;
string nama;

Console.WriteLine("Aplikasi Nilai Siswa");

Console.Write("Input Nama: ");
nama = Console.ReadLine();

Console.Write("Input Nilai: ");
nilai = int.Parse(Console.ReadLine());

if (nilai >= 75)
    Console.WriteLine("Selamat, Anda lulus!");
else
    Console.WriteLine("Maaf, Anda belum lulus");

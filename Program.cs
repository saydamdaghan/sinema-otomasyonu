
using System;
class Program
{
    static void Populasyon(int[,,,] dizi)
    {
        Random rnd = new Random();
        for(int a = 0; a < dizi.GetLength(0); a++)
        {
            for(int b = 0; b < dizi.GetLength(1); b++)
            {
                for(int c = 0; c < dizi.GetLength(2); c++)
                {
                    for(int d = 0; d < dizi.GetLength(3); d++)
                    {
                        dizi[a, b, c, d] = rnd.Next(0, 2);
                    }
                }
            }
        }
    }

    static void FilmEslestir(int[,] dizi)
    {
        Random rnd = new Random();
        int secim = 0;
        int[] kullanilan = {0, 0, 0, 0};
        for(int a = 0; a < dizi.GetLength(0); a++)
        {
            for (int i = 0; i < kullanilan.Length; i++)
            {
                kullanilan[i] = 0;
            }
            for(int b = 0; b < dizi.GetLength(1); b++)
            {
                while(true)
                {
                    secim = rnd.Next(0, 4);
                    if (kullanilan[secim] == 0)
                    {
                        dizi[a, b] = secim;
                        kullanilan[secim] = 1;
                        break;
                    }
                    else
                    {
                        continue;
                    }
                }
            }
        }
    }
    
    static void SatirYaz(char karakter, int adet)
    {
        for(int i = 0; i < adet; i++)
        {
            Console.Write(karakter);
        }
        Console.WriteLine("");
    }

    static int SayiOku()
    {
        int sayi;
        if (int.TryParse(Console.ReadLine(), out sayi))
        {
            return sayi;  
        }
        return -1;         
    }

    static void KoltukAl(int[,,,] dizi, int seans, int salon, int satir, int sutun)
    {
        dizi[seans, salon, satir, sutun] = 1;
    }

    static int AnaMenu()
    {
        SatirYaz('=', 10);
        Console.WriteLine("Sinema Otomasyonu");
        Console.WriteLine("1) Vizyondaki Filmler");
        Console.WriteLine("2) Bilet Rezervasyonu");
        Console.WriteLine("3) Doluluk Durumu");
        Console.WriteLine("4) Biletlerim");
        Console.WriteLine("0) Yönetici Paneli");
        SatirYaz('=', 10);
        
        Console.WriteLine("");

        return SayiOku();
    }

    static void VizyondakiFilmler(string[] liste)
    {
        Console.WriteLine("");
        SatirYaz('#', 10);
        Console.WriteLine("Vizyondaki Filmler");
        for(int i = 0; i < liste.Length; i++)
        {
            Console.WriteLine((i + 1) + "- " + liste[i]);
        }
        SatirYaz('#', 10);
        Console.WriteLine("");
    }

    static void SeansSecim()
    {
        Console.WriteLine("");
        SatirYaz('#', 10);
        Console.WriteLine("Seans Seçimi");
        Console.WriteLine("1 - 15.00");
        Console.WriteLine("2 - 20.00");
        SatirYaz('#', 10);
        Console.WriteLine("");
    }

    static void SalonSecim()
    {
        Console.WriteLine("");
        SatirYaz('#', 10);
        Console.WriteLine("Salon Seçimi");
        Console.WriteLine("1 - J Salonu");
        Console.WriteLine("2 - K Salonu");
        Console.WriteLine("3 - L Salonu");
        Console.WriteLine("4 - M Salonu");
        SatirYaz('#', 10);
        Console.WriteLine("");
    }

    static void Biletlerim(string[][] dizi, int biletSayisi)
    {
        Console.WriteLine("");
        SatirYaz('#', 10);
        Console.WriteLine("Biletlerim");

        if (biletSayisi == 0)
        {
            Console.WriteLine("Henüz bilet almadınız.");
        }

        for(int i = 0; i < biletSayisi; i++)
        {
            Console.WriteLine((i + 1) + "- " +
                dizi[i][0] + " | " +           
                dizi[i][1] + " | " +           
                dizi[i][2] + " Salonu | " +    
                dizi[i][3] + dizi[i][4]);      
        }
        SatirYaz('#', 10);
        Console.WriteLine("");
    }

    static void YoneticiPaneli()
    {
        Console.WriteLine("");
        SatirYaz('#', 10);
        Console.WriteLine("1 - Koltuk Yönetimi");
        Console.WriteLine("2 - Film Yönetimi");
        Console.WriteLine("3 - Bilet Yönetimi");
        Console.WriteLine("4 - Salon Yönetimi");
        Console.WriteLine("5 - Muhasebe");
        Console.WriteLine("0 - Ana Menü");
        SatirYaz('#', 10);
        Console.WriteLine("");
    }

    static void Main(string[] args)
    {
        Random rnd = new Random();
        int adminPasskey = 1892;
        int biletFiyati = 150;
        int menuSecim;
        string secilenHarf = "";
        int secilenNumara = -1;
        int sutunSecim = 0;
        int satirSecim = 0;
        int seansSecim = 0;
        int salonSecim;
        int filmSecim = 0;
        int temp;
        int biletSayisi = 0;                       
        string[][] biletlerim = new string[5][];
        for(int i = 0; i < 5; i++)
        {
            biletlerim[i] = new string[5];
        }
        int[,] filmEslesme = new int[2, 4];
        string[] filmler = {"A Filmi", "B Filmi", "C Filmi", "D Filmi"};
        string[] seans = {"15.00", "20.00"};
        string[] salon = {"J", "K", "L", "M"};
        string[] satirHarf = {"A", "B", "C", "D", "E", "F", "G", "H"};
        int[] sutunNumara = {1, 2, 3, 4, 5, 6};
        int[,,,] doluluk = new int[2, 4, 8, 6]; // 2 Seans, 4 Salon, 8 Satır, 6 Sütun
        Populasyon(doluluk);
        FilmEslestir(filmEslesme);
    
        do
        {
            menuSecim = AnaMenu();

            if (menuSecim < 0 || menuSecim > 4)
            {
                SatirYaz('-', 10);
                Console.WriteLine("Geçersiz seçim yaptınız. Tekrar deneyin.");
                SatirYaz('-', 10);
                Console.WriteLine("");
            }
            else if (menuSecim == 1)
            {
                VizyondakiFilmler(filmler);
                continue;
            }
            else if (menuSecim == 3)
            {
                do
                {
                    SeansSecim();
                    temp = SayiOku();
                    if ((temp  == 1) || (temp  == 2))
                    {
                        Console.WriteLine("");
                        SatirYaz('-', 10);
                        Console.WriteLine("Seçim başarılı.");
                        SatirYaz('-', 10);
                        Console.WriteLine("");
                        seansSecim = temp - 1;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("");
                        SatirYaz('-', 10);
                        Console.WriteLine("Geçersiz giriş, lütfen tekrar deneyin.");
                        SatirYaz('-', 10);
                        Console.WriteLine("");
                        continue;
                    }
                }
                while(true);

                do
                {
                    SalonSecim();
                    temp = SayiOku();
                    if ((temp >= 1) && (temp  <= 4))
                    {
                        Console.WriteLine("");
                        SatirYaz('-', 10);
                        Console.WriteLine("Seçim başarılı.");
                        SatirYaz('-', 10);
                        Console.WriteLine("");
                        salonSecim = temp - 1;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("");
                        SatirYaz('-', 10);
                        Console.WriteLine("Geçersiz giriş, lütfen tekrar deneyin.");
                        SatirYaz('-', 10);
                        Console.WriteLine("");
                        continue;
                    }
                }
                while(true);

                Console.Write("  ");
                for (int k = 0; k < doluluk.GetLength(3); k++)
                {
                    Console.Write((k + 1) + " ");
                }
                Console.WriteLine("");

                for (int i = 0; i < doluluk.GetLength(2); i++)       
                {
                    Console.Write(satirHarf[i] + " ");                
                    for (int j = 0; j < doluluk.GetLength(3); j++)   
                    {
                        if (doluluk[seansSecim, salonSecim, i, j] == 0)
                            Console.Write("_ ");
                        else
                            Console.Write("X ");
                    }
                    Console.WriteLine("");
                }

                Console.WriteLine("");
            }
            else if (menuSecim == 4)
            {
                Biletlerim(biletlerim, biletSayisi);   
            }
            else if (menuSecim == 0)
            {
                do
                {
                    Console.WriteLine("");
                    SatirYaz('!', 10);
                    Console.WriteLine("Lütfen yönetici şifresini girin: ");
                    SatirYaz('!', 10);
                    Console.WriteLine("");

                    if (SayiOku() == adminPasskey)
                    {
                        Console.WriteLine("Yönetici girişi başarılı, yönlendiriliyor...");
                        do
                        {
                            YoneticiPaneli();
                            menuSecim = SayiOku();

                            if (menuSecim == 1)
                            {
                                do
                                {
                                    SeansSecim();
                                    temp = SayiOku();
                                    if ((temp == 1) || (temp == 2))
                                    {
                                        seansSecim = temp - 1;
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("");
                                        SatirYaz('-', 10);
                                        Console.WriteLine("Geçersiz giriş, lütfen tekrar deneyin.");
                                        SatirYaz('-', 10);
                                        Console.WriteLine("");
                                        continue;
                                    }
                                }
                                while(true);

                                do
                                {
                                    SalonSecim();
                                    temp = SayiOku();
                                    if ((temp >= 1) && (temp <= 4))
                                    {
                                        salonSecim = temp - 1;
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("");
                                        SatirYaz('-', 10);
                                        Console.WriteLine("Geçersiz giriş, lütfen tekrar deneyin.");
                                        SatirYaz('-', 10);
                                        Console.WriteLine("");
                                        continue;
                                    }
                                }
                                while(true);

                                Console.WriteLine("");
                                Console.Write("  ");
                                for (int k = 0; k < doluluk.GetLength(3); k++)
                                {
                                    Console.Write((k + 1) + " ");
                                }
                                Console.WriteLine("");
                                for (int i = 0; i < doluluk.GetLength(2); i++)
                                {
                                    Console.Write(satirHarf[i] + " ");
                                    for (int j = 0; j < doluluk.GetLength(3); j++)
                                    {
                                        if (doluluk[seansSecim, salonSecim, i, j] == 0)
                                            Console.Write("_ ");
                                        else
                                            Console.Write("X ");
                                    }
                                    Console.WriteLine("");
                                }
                                Console.WriteLine("");

                                bool secildi = false;
                                do
                                {
                                    Console.WriteLine("Durumunu değiştirmek istediğiniz koltuğun harfini girin: ");
                                    secilenHarf = Console.ReadLine().ToUpper();

                                    for (int i = 0; i < satirHarf.Length; i++)
                                    {
                                        if (secilenHarf == satirHarf[i])
                                        {
                                            satirSecim = i;
                                            secildi = true;
                                            break;
                                        }
                                    }

                                    if (secildi == false)
                                    {
                                        Console.WriteLine("Lütfen geçerli bir harf girin!");
                                    }
                                }
                                while (secildi == false);

                                secildi = false;
                                do
                                {
                                    Console.WriteLine("Durumunu değiştirmek istediğiniz koltuğun numarasını girin: ");
                                    secilenNumara = SayiOku();

                                    for (int i = 0; i < sutunNumara.Length; i++)
                                    {
                                        if (secilenNumara == sutunNumara[i])
                                        {
                                            sutunSecim = i;
                                            secildi = true;
                                            break;
                                        }
                                    }

                                    if (secildi == false)
                                    {
                                        Console.WriteLine("Lütfen geçerli bir numara girin!");
                                    }
                                }
                                while (secildi == false);

                                if (doluluk[seansSecim, salonSecim, satirSecim, sutunSecim] == 0)
                                {
                                    doluluk[seansSecim, salonSecim, satirSecim, sutunSecim] = 1;
                                    Console.WriteLine("");
                                    SatirYaz('-', 10);
                                    Console.WriteLine(satirHarf[satirSecim] + sutunNumara[sutunSecim] + " koltuğu dolu olarak işaretlendi.");
                                    SatirYaz('-', 10);
                                    Console.WriteLine("");
                                }
                                else
                                {
                                    doluluk[seansSecim, salonSecim, satirSecim, sutunSecim] = 0;
                                    Console.WriteLine("");
                                    SatirYaz('-', 10);
                                    Console.WriteLine(satirHarf[satirSecim] + sutunNumara[sutunSecim] + " koltuğu boş olarak işaretlendi.");
                                    SatirYaz('-', 10);
                                    Console.WriteLine("");
                                }
                            }
                            else if (menuSecim == 2)
                            {
                                do
                                {
                                    VizyondakiFilmler(filmler);
                                    Console.WriteLine("");
                                    SatirYaz('#', 10);
                                    Console.WriteLine("Değişiklik istediğiniz filmi seçin: ");
                                    SatirYaz('#', 10);
                                    Console.WriteLine("");

                                    temp = SayiOku();
                                    if ((temp >= 1) && (temp <= filmler.Length))
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("");
                                        SatirYaz('-', 10);
                                        Console.WriteLine("Geçersiz giriş, lütfen tekrar deneyin.");
                                        SatirYaz('-', 10);
                                        Console.WriteLine("");
                                        continue;
                                    }
                                }
                                while(true);

                                Console.WriteLine("");
                                SatirYaz('#', 10);
                                Console.WriteLine("Seçilen Film: " + filmler[temp - 1]);
                                Console.WriteLine("Lütfen yeni filmi girin: ");
                                SatirYaz('#', 10);
                                Console.WriteLine("");

                                filmler[temp - 1] = Console.ReadLine();

                                Console.WriteLine("");
                                SatirYaz('#', 10);
                                Console.WriteLine("Başarıyla değiştirildi: " + filmler[temp - 1]);
                                SatirYaz('#', 10);
                                Console.WriteLine("");
                            }
                            else if (menuSecim == 3)
                            {
                                Biletlerim(biletlerim, biletSayisi);

                                if (biletSayisi == 0)
                                {
                                    continue;
                                }

                                do
                                {
                                    Console.WriteLine("İptal etmek istediğiniz biletin numarasını girin (0 - Geri): ");
                                    temp = SayiOku();
                                    if ((temp >= 0) && (temp <= biletSayisi))
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("");
                                        SatirYaz('-', 10);
                                        Console.WriteLine("Geçersiz giriş, lütfen tekrar deneyin.");
                                        SatirYaz('-', 10);
                                        Console.WriteLine("");
                                        continue;
                                    }
                                }
                                while(true);

                                if (temp == 0)
                                {
                                    continue;
                                }

                                int iptalSeans = Array.IndexOf(seans, biletlerim[temp - 1][1]);
                                int iptalSalon = Array.IndexOf(salon, biletlerim[temp - 1][2]);
                                int iptalSatir = Array.IndexOf(satirHarf, biletlerim[temp - 1][3]);
                                int iptalSutun = Convert.ToInt32(biletlerim[temp - 1][4]) - 1;

                                doluluk[iptalSeans, iptalSalon, iptalSatir, iptalSutun] = 0;

                                for (int i = temp - 1; i < biletSayisi - 1; i++)
                                {
                                    for (int j = 0; j < biletlerim[i].Length; j++)
                                    {
                                        biletlerim[i][j] = biletlerim[i + 1][j];
                                    }
                                }
                                for (int j = 0; j < biletlerim[biletSayisi - 1].Length; j++)
                                {
                                    biletlerim[biletSayisi - 1][j] = null;
                                }
                                biletSayisi--;

                                Console.WriteLine("");
                                SatirYaz('-', 10);
                                Console.WriteLine("Bilet başarıyla iptal edildi.");
                                SatirYaz('-', 10);
                                Console.WriteLine("");
                            }
                            else if (menuSecim == 4)
                            {
                                Console.WriteLine("");
                                SatirYaz('#', 10);
                                Console.WriteLine("Salon - Film Eşleşmeleri");
                                for (int a = 0; a < filmEslesme.GetLength(0); a++)
                                {
                                    Console.WriteLine("");
                                    Console.WriteLine(seans[a] + " Seansı");
                                    for (int b = 0; b < filmEslesme.GetLength(1); b++)
                                    {
                                        Console.WriteLine(salon[b] + " Salonu: " + filmler[filmEslesme[a, b]]);
                                    }
                                }
                                SatirYaz('#', 10);
                                Console.WriteLine("");

                                Console.WriteLine("Değişiklik yapmak istiyor musunuz? (1 - Evet / 0 - Hayır)");
                                if (SayiOku() != 1)
                                {
                                    continue;
                                }

                                do
                                {
                                    SeansSecim();
                                    temp = SayiOku();
                                    if ((temp == 1) || (temp == 2))
                                    {
                                        seansSecim = temp - 1;
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("");
                                        SatirYaz('-', 10);
                                        Console.WriteLine("Geçersiz giriş, lütfen tekrar deneyin.");
                                        SatirYaz('-', 10);
                                        Console.WriteLine("");
                                        continue;
                                    }
                                }
                                while(true);

                                do
                                {
                                    SalonSecim();
                                    temp = SayiOku();
                                    if ((temp >= 1) && (temp <= 4))
                                    {
                                        salonSecim = temp - 1;
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("");
                                        SatirYaz('-', 10);
                                        Console.WriteLine("Geçersiz giriş, lütfen tekrar deneyin.");
                                        SatirYaz('-', 10);
                                        Console.WriteLine("");
                                        continue;
                                    }
                                }
                                while(true);

                                do
                                {
                                    Console.WriteLine(salon[salonSecim] + " Salonunda oynatılacak filmi seçin: ");
                                    VizyondakiFilmler(filmler);
                                    temp = SayiOku();
                                    if ((temp >= 1) && (temp <= filmler.Length))
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("");
                                        SatirYaz('-', 10);
                                        Console.WriteLine("Geçersiz giriş, lütfen tekrar deneyin.");
                                        SatirYaz('-', 10);
                                        Console.WriteLine("");
                                        continue;
                                    }
                                }
                                while(true);

                                int yeniFilm = temp - 1;
                                int eskiFilm = filmEslesme[seansSecim, salonSecim];

                                Console.WriteLine("");
                                SatirYaz('-', 10);
                                for (int b = 0; b < filmEslesme.GetLength(1); b++)
                                {
                                    if (filmEslesme[seansSecim, b] == yeniFilm)
                                    {
                                        filmEslesme[seansSecim, b] = eskiFilm;
                                        Console.WriteLine(filmler[eskiFilm] + " filmi " + salon[b] + " Salonuna taşındı.");
                                        break;
                                    }
                                }
                                filmEslesme[seansSecim, salonSecim] = yeniFilm;

                                Console.WriteLine(salon[salonSecim] + " Salonunda artık " + filmler[yeniFilm] + " oynuyor.");
                                SatirYaz('-', 10);
                                Console.WriteLine("");
                            }
                            else if (menuSecim == 5)
                            {
                                int toplamDolu = 0;

                                Console.WriteLine("");
                                SatirYaz('#', 10);
                                Console.WriteLine("Muhasebe");
                                for (int a = 0; a < doluluk.GetLength(0); a++)
                                {
                                    Console.WriteLine("");
                                    Console.WriteLine(seans[a] + " Seansı");
                                    for (int b = 0; b < doluluk.GetLength(1); b++)
                                    {
                                        int salonDolu = 0;
                                        for (int c = 0; c < doluluk.GetLength(2); c++)
                                        {
                                            for (int d = 0; d < doluluk.GetLength(3); d++)
                                            {
                                                if (doluluk[a, b, c, d] == 1)
                                                {
                                                    salonDolu++;
                                                }
                                            }
                                        }
                                        toplamDolu += salonDolu;
                                        Console.WriteLine(salon[b] + " Salonu (" + filmler[filmEslesme[a, b]] + "): " + salonDolu + " bilet - " + (salonDolu * biletFiyati) + " TL");
                                    }
                                }
                                Console.WriteLine("");
                                Console.WriteLine("Bilet fiyatı: " + biletFiyati + " TL");
                                Console.WriteLine("Toplam satılan bilet: " + toplamDolu);
                                Console.WriteLine("Toplam gelir: " + (toplamDolu * biletFiyati) + " TL");
                                SatirYaz('#', 10);
                                Console.WriteLine("");
                            }
                            else if (menuSecim == 0)
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("");
                                SatirYaz('-', 10);
                                Console.WriteLine("Hatalı seçim. Tekrar deneyin.");
                                SatirYaz('-', 10);
                                Console.WriteLine("");
                            }
                        }
                        while(true);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Hatalı şifre!");
                        break;
                    }
                }
                while(true);
            }
            else if (menuSecim == 2)
            {
                if (biletSayisi == biletlerim.Length)
                {
                    Console.WriteLine("");
                    SatirYaz('-', 10);
                    Console.WriteLine("En fazla " + biletlerim.Length + " bilet alabilirsiniz.");
                    SatirYaz('-', 10);
                    Console.WriteLine("");
                    continue;
                }

                filmSecim = 0;
                do
                {
                    Console.WriteLine("Lütfen bir film seçin.");
                    VizyondakiFilmler(filmler);
                    switch(SayiOku())
                    {
                        case 1: 
                        filmSecim = 1;
                        Console.WriteLine("");
                        SatirYaz('-', 10);
                        Console.WriteLine(filmler[filmSecim - 1] + " başarıyla seçildi.");
                        SatirYaz('-', 10);
                        Console.WriteLine("");
                        break;

                        case 2: 
                        filmSecim = 2;
                        Console.WriteLine("");
                        SatirYaz('-', 10);
                        Console.WriteLine(filmler[filmSecim - 1] + " başarıyla seçildi.");
                        SatirYaz('-', 10);
                        Console.WriteLine("");
                        break;

                        case 3:
                        filmSecim = 3;
                        Console.WriteLine("");
                        SatirYaz('-', 10);
                        Console.WriteLine(filmler[filmSecim - 1] + " başarıyla seçildi.");
                        SatirYaz('-', 10);
                        Console.WriteLine("");
                        break;

                        case 4:
                        filmSecim = 4;
                        Console.WriteLine("");
                        SatirYaz('-', 10);
                        Console.WriteLine(filmler[filmSecim - 1] + " başarıyla seçildi.");
                        SatirYaz('-', 10);
                        Console.WriteLine("");
                        break;

                        default: 
                        Console.WriteLine("");
                        SatirYaz('-', 10);
                        Console.WriteLine("Geçersiz giriş. Tekrar deneyin.");
                        SatirYaz('-', 10);
                        Console.WriteLine("");
                        break;
                    }
                }
                while(filmSecim != 1 && filmSecim != 2 && filmSecim != 3 && filmSecim != 4);

                seansSecim = 0;
                do
                {
                    SeansSecim();
                    switch(SayiOku())
                    {
                        case 1: 
                        seansSecim = 1;
                        Console.WriteLine("");
                        SatirYaz('-', 10);
                        Console.WriteLine(seans[seansSecim - 1] + " seansı başarıyla seçildi.");
                        SatirYaz('-', 10);
                        Console.WriteLine("");
                        break;

                        case 2: 
                        seansSecim = 2;
                        Console.WriteLine("");
                        SatirYaz('-', 10);
                        Console.WriteLine(seans[seansSecim - 1] + " seansı başarıyla seçildi.");
                        SatirYaz('-', 10);
                        Console.WriteLine("");
                        break;

                        default: 
                        Console.WriteLine("");
                        SatirYaz('-', 10);
                        Console.WriteLine("Geçersiz giriş. Tekrar deneyin.");
                        SatirYaz('-', 10);
                        Console.WriteLine("");
                        break;
                    }
                }
                while(seansSecim != 1 && seansSecim != 2);

                salonSecim = -1;
                for (int b = 0; b < filmEslesme.GetLength(1); b++)
                {
                    if (filmEslesme[seansSecim - 1, b] == filmSecim - 1)
                    {
                        salonSecim = b;
                        break;
                    }
                }
                Console.WriteLine(filmler[filmSecim - 1] + ", " + seans[seansSecim - 1] + " seansında " + salon[salonSecim] + " salonunda oynuyor.");
                Console.WriteLine("");

                Console.Write("  ");
                for (int k = 0; k < doluluk.GetLength(3); k++)
                {
                    Console.Write((k + 1) + " ");
                }
                Console.WriteLine("");
                for (int i = 0; i < doluluk.GetLength(2); i++)
                {
                    Console.Write(satirHarf[i] + " ");
                    for (int j = 0; j < doluluk.GetLength(3); j++)
                    {
                        if (doluluk[seansSecim - 1, salonSecim, i, j] == 0)
                            Console.Write("_ ");
                        else
                            Console.Write("X ");
                    }
                    Console.WriteLine("");
                }
                Console.WriteLine("");

                int bosKoltuk = 0;
                for (int i = 0; i < doluluk.GetLength(2); i++)
                {
                    for (int j = 0; j < doluluk.GetLength(3); j++)
                    {
                        if (doluluk[seansSecim - 1, salonSecim, i, j] == 0)
                        {
                            bosKoltuk++;
                        }
                    }
                }
                if (bosKoltuk == 0)
                {
                    SatirYaz('-', 10);
                    Console.WriteLine("Bu seansta salon tamamen dolu. Başka bir seans seçin.");
                    SatirYaz('-', 10);
                    Console.WriteLine("");
                    continue;
                }

                bool koltukAlindi = false;
                do
                {
                    bool secildi = false;
                    do
                    {
                        Console.WriteLine("Lütfen satın almak istediğiniz koltuğun harfini girin: ");
                        secilenHarf = Console.ReadLine().ToUpper();

                        for (int i = 0; i < satirHarf.Length; i++)
                        {
                            if (secilenHarf == satirHarf[i])
                            {
                                satirSecim = i;
                                secildi = true;
                                break;
                            }
                        }

                        if (secildi == false)
                        {
                            Console.WriteLine("Lütfen geçerli bir harf girin!");
                        }
                    }
                    while (secildi == false);

                    secildi = false;
                    do
                    {
                        Console.WriteLine("Lütfen satın almak istediğiniz koltuğun numarasını girin: ");
                        secilenNumara = SayiOku();

                        for (int i = 0; i < sutunNumara.Length; i++)
                        {
                            if (secilenNumara == sutunNumara[i])
                            {
                                sutunSecim = i;
                                secildi = true;
                                break;
                            }
                        }

                        if (secildi == false)
                        {
                            Console.WriteLine("Lütfen geçerli bir numara girin!");
                        }
                    }
                    while (secildi == false);

                    if (doluluk[seansSecim - 1, salonSecim, satirSecim, sutunSecim] == 1)
                    {
                        Console.WriteLine("");
                        SatirYaz('-', 10);
                        Console.WriteLine("Bu koltuk dolu! Lütfen başka bir koltuk seçin.");
                        SatirYaz('-', 10);
                        Console.WriteLine("");
                    }
                    else
                    {
                        KoltukAl(doluluk, seansSecim - 1, salonSecim, satirSecim, sutunSecim);

                        biletlerim[biletSayisi][0] = filmler[filmSecim - 1];
                        biletlerim[biletSayisi][1] = seans[seansSecim - 1];
                        biletlerim[biletSayisi][2] = salon[salonSecim];
                        biletlerim[biletSayisi][3] = satirHarf[satirSecim];
                        biletlerim[biletSayisi][4] = sutunNumara[sutunSecim].ToString();
                        biletSayisi++;

                        Console.WriteLine("");
                        SatirYaz('-', 10);
                        Console.WriteLine(satirHarf[satirSecim] + sutunNumara[sutunSecim] + " koltuğu başarıyla alındı. (" + biletSayisi + "/" + biletlerim.Length + ")");
                        SatirYaz('-', 10);
                        Console.WriteLine("");
                        koltukAlindi = true;
                    }
                }
                while (koltukAlindi == false);
            }
        }
        while(true);
    }
}

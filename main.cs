using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Dama1
{
    class Program
    {
        const int dama = 4; // konstanta urèující hodnotu dámy, hodnota obyèejného kamene je 1
        const int zed = 8;
        const int MAX = 1000;
        const int maxdelka = 14; // maximální délka tahu (nepøedpokládá se více jak 7 skokù)
        const int maxpocettahu = 40;
        const int maxhloubka = 12;


        // pomocná funkce sloužící k prohledávání pouze èerných políèek šachovnice, urèuje pozici prvního v daném sloupci
        static int zacateksloupce(int sloupec)
        {
            if (sloupec % 2 == 0) return 2;
            else return 1;
        }

        // vrací absolutní hodnotu celého èísla
        static int abs(int cislo)
        {
            if (cislo > 0) return cislo;
            else return -cislo;
        }

        // vrací znaménko celého èísla (-1 pro záporné, 1 pro kladné, 0 pro nulu)
        static int znam(int cislo)
        {
            if (cislo > 0) return 1;
            else if (cislo < 0) return -1;
            else return 0;
        }

        static bool jecislo (string s)
        {
            if (s.Length == 0) return false;
            else
                for (int i = 0; i < s.Length; i++)
                    if (s[i] < '0' || s[i] > '9')
                        return false;
            return true;
        }

        // ohodnotí danou pozici na šachovnici na základì hodnot figur
        static int hodnoceni(int[,] sach)
        {
            int hodnota = 0;
            for (int i = 1; i <= 8; i++)
                for (int j = 1; j <= 8; j++)
                    hodnota += sach[i, j];
            return hodnota;
        }

        static void prohledejkamenem(int[,] sach, int[] tah, int delkatahu, ref int[][] tahy, ref int pocettahu, int bily)
        {
            int i = tah[delkatahu - 2]; int j = tah[delkatahu - 1];
            bool zrani = false;
            for (int smer = -1; smer <= 1; smer += 2)
            {
                if ((sach[i + smer, j + bily] == -bily | sach[i + smer, j + bily] == -dama * bily) && sach[i + 2 * smer, j + 2 * bily] == 0)
                {
                    zrani = true;
                    int[] novytah = new int[delkatahu + 5];
                    Array.Copy(tah, novytah, delkatahu + 1);
                    novytah[delkatahu] = i + 2 * smer; novytah[delkatahu + 1] = j + 2 * bily;
                    prohledejkamenem(sach, novytah, delkatahu + 2, ref tahy, ref pocettahu, bily);
                }
            }
            if (!zrani)
            {
                tah[delkatahu] = -1;
                tahy[pocettahu] = new int[delkatahu + 1];
                Array.Copy(tah, tahy[pocettahu], delkatahu + 1);
                pocettahu++;
            }
        }

        /* prohledávání šachovnice kamenem pøi žraní
        static void prohledejkamenem(int[,] sach, int[] tah, int delkatahu, ref int[][] tahy, ref int pocettahu, int bily)
        {
            int i = tah[delkatahu - 2]; int j = tah[delkatahu - 1];
            tah[delkatahu] = -1;
            tahy[pocettahu] = new int[delkatahu + 1];
            Array.Copy(tah, tahy[pocettahu], delkatahu + 1);
            pocettahu++;
            for (int smer = -1; smer <= 1; smer += 2)
            {
                if ((sach[i + smer, j + bily] == -bily | sach[i + smer, j + bily] == -dama * bily) && sach[i + 2 * smer, j + 2 * bily] == 0)
                {
                    int[] novytah = new int[delkatahu + 5];
                    Array.Copy(tah, novytah, delkatahu + 1);
                    novytah[delkatahu] = i + 2 * smer; novytah[delkatahu + 1] = j + 2 * bily;
                    prohledejkamenem(sach, novytah, delkatahu + 2, ref tahy, ref pocettahu, bily);
                }
            }
        } */


        static void prohledejdamou(int[,] sach, int[] tah, int delkatahu, ref int[][] tahy, ref int pocettahu, int bily)
        {
            int i = tah[delkatahu - 2]; int j = tah[delkatahu - 1];
            tah[delkatahu] = -1;
            tahy[pocettahu] = new int[delkatahu + 1];
            Array.Copy(tah, tahy[pocettahu], delkatahu + 1);
            pocettahu++;
            for (int smerx = -1; smerx <= 1; smerx += 2)
                for (int smery = -1; smery <= 1; smery += 2)
                {
                    int vzdalenost = 1;
                    for (int d = 1; sach[i + d * smerx, j + d * smery] == 0; d++)
                        vzdalenost++;
                    if (sach[i + vzdalenost * smerx, j + vzdalenost * smery] == -1 * bily || sach[i + vzdalenost * smerx, j + vzdalenost * smery] == -dama * bily)
                    {
                        int[,] novasach = new int[10, 10];
                        for (int k = 0; k <= 9; k++)
                            for (int l = 0; l <= 9; l++)
                                novasach[k, l] = sach[k, l];
                        novasach[i + (vzdalenost) * smerx, j + (vzdalenost) * smery] = zed; // z pøeskoèeného kamene se stane zeï, aby pøes nìj dáma nemohla skoèit vícekrát
                        for (int d = 1; sach[i + (vzdalenost + d) * smerx, j + (vzdalenost + d) * smery] == 0; d++)
                        {
                            int[] novytah = new int[delkatahu + 5];
                            Array.Copy(tah, novytah, delkatahu + 1);
                            novytah[delkatahu] = i + (vzdalenost + d) * smerx; novytah[delkatahu + 1] = j + (vzdalenost + d) * smery;
                            prohledejdamou(novasach, novytah, delkatahu + 2, ref tahy, ref pocettahu, bily);
                        }
                    }
                }
        }

        /* prohledávání šachovnice dámou pøi žraní
        static void prohledejdamou(int[,] sach, int[] tah, int delkatahu, ref int[][] tahy, ref int pocettahu, int bily)
        {
            int i = tah[delkatahu - 2]; int j = tah[delkatahu - 1];
            tah[delkatahu] = -1;
            tahy[pocettahu] = new int[delkatahu + 1];
            Array.Copy(tah, tahy[pocettahu], delkatahu + 1);
            pocettahu++;
            for (int smerx = -1; smerx <= 1; smerx += 2)
                for (int smery = -1; smery <= 1; smery += 2)
                {
                    int vzdalenost = 1;
                    for (int d = 1; sach[i + d * smerx, j + d * smery] == 0; d++)
                        vzdalenost++;
                    if (sach[i + vzdalenost * smerx, j + vzdalenost * smery] == -1 * bily || sach[i + vzdalenost * smerx, j + vzdalenost * smery] == -dama * bily)
                    {                     
                        int[,] novasach = new int[10, 10];
                        for (int k = 0; k <= 9; k++)
                            for (int l = 0; l <= 9; l++)
                                novasach[k, l] = sach[k, l];
                        novasach[i + (vzdalenost) * smerx, j + (vzdalenost) * smery] = zed; // z pøeskoèeného kamene se stane zeï, aby pøes nìj dáma nemohla skoèit vícekrát
                        for (int d = 1; sach[i + (vzdalenost + d) * smerx, j + (vzdalenost + d) * smery] == 0; d++)
                        {
                            int[] novytah = new int[delkatahu + 5];
                            Array.Copy(tah, novytah, delkatahu + 1);
                            novytah[delkatahu] = i + (vzdalenost + d) * smerx; novytah[delkatahu + 1] = j + (vzdalenost + d) * smery;
                            prohledejdamou(novasach, novytah, delkatahu + 2, ref tahy, ref pocettahu, bily);
                        }
                    }
                }
        } */

        static int[][] generujtahy(int[,] sach, int bily)
        {
            int[][] tahy = new int[maxpocettahu][];
            int pocettahu = 0;
            bool zrani = false;
            bool zranidamou = false;
            for (int i = 1; i <= 8; i++)
                for (int j = zacateksloupce(i); j <= 8; j += 2)
                {
                    if (sach[i, j] * bily == 1 & !zranidamou)
                    {
                        if (!zrani)
                        {
                            for (int smer = -1; smer <= 1; smer += 2)
                            {
                                if (sach[i + smer, j + bily] == 0)
                                {
                                    tahy[pocettahu] = new int[5];
                                    tahy[pocettahu][0] = i; tahy[pocettahu][1] = j; tahy[pocettahu][2] = i + smer; tahy[pocettahu][3] = j + bily; tahy[pocettahu][4] = -1;
                                    pocettahu++;
                                }
                            }
                        }
                        for (int smer = -1; smer <= 1; smer += 2)
                        {
                            if ((sach[i + smer, j + bily] == -bily | sach[i + smer, j + bily] == -dama * bily) && sach[i + 2 * smer, j + 2 * bily] == 0)
                            {
                                if (!zrani)
                                {
                                    zrani = true;
                                    pocettahu = 0;
                                    tahy = new int[maxpocettahu][];
                                }
                                int[] tah = new int[maxdelka];
                                tah[0] = i; tah[1] = j; tah[2] = i + 2 * smer; tah[3] = j + 2 * bily;
                                prohledejkamenem(sach, tah, 4, ref tahy, ref pocettahu, bily);
                            }
                        }
                    }
                    if (sach[i, j] * bily == 4)
                    {
                        for (int smerx = -1; smerx <= 1; smerx += 2)
                        {
                            for (int smery = -1; smery <= 1; smery += 2)
                            {
                                int vzdalenost = 1;
                                for (int d = 1; sach[i + d * smerx, j + d * smery] == 0; d++)
                                {
                                    vzdalenost++;
                                    if (!zrani && !zranidamou)
                                    {
                                        tahy[pocettahu] = new int[5];
                                        tahy[pocettahu][0] = i; tahy[pocettahu][1] = j; tahy[pocettahu][2] = i + d * smerx; tahy[pocettahu][3] = j + d * smery; tahy[pocettahu][4] = -1;
                                        pocettahu++;
                                    }
                                }
                                if (sach[i + vzdalenost * smerx, j + vzdalenost * smery] == -1 * bily || sach[i + vzdalenost * smerx, j + vzdalenost * smery] == -dama * bily)
                                {
                                    int[,] novasach = new int[10, 10];
                                    for (int k = 0; k <= 9; k++)
                                        for (int l = 0; l <= 9; l++)
                                            novasach[k, l] = sach[k, l];
                                    novasach[i, j] = 0;
                                    novasach[i + (vzdalenost) * smerx, j + (vzdalenost) * smery] = zed;
                                    for (int d = 1; sach[i + (vzdalenost + d) * smerx, j + (vzdalenost + d) * smery] == 0; d++)
                                    {
                                        if (!zranidamou)
                                        {
                                            zranidamou = true;
                                            pocettahu = 0;
                                            tahy = new int[maxpocettahu][];
                                        }
                                        int[] tah = new int[maxdelka];
                                        tah[0] = i; tah[1] = j; tah[2] = i + (vzdalenost + d) * smerx; tah[3] = j + (vzdalenost + d) * smery;
                                        prohledejdamou(novasach, tah, 4, ref tahy, ref pocettahu, bily);
                                    }
                                }
                            }
                        }
                    }
                }
            tahy[pocettahu] = new int[1];
            tahy[pocettahu][0] = -1;
            pocettahu++;
            return tahy;
        }

        // zjistí, zda hráè mùže táhnout - kritérium pro prohru
        static bool tahnout(int[,] sach, int bily)
        {
            for (int i = 1; i <= 8; i++)
                for (int j = zacateksloupce(i); j <= 8; j += 2)
                {
                    if (sach[i, j] * bily == 1)
                    {
                        if (sach[i - 1, j + bily] == 0)
                            return true;
                        if (sach[i + 1, j + bily] == 0)
                            return true;
                        if ((sach[i + 1, j + bily] == -bily | sach[i + 1, j + bily] == -dama * bily) && sach[i + 2, j + 2 * bily] == 0)
                            return true;
                        if ((sach[i - 1, j + bily] == -bily | sach[i - 1, j + bily] == -dama * bily) && sach[i - 2, j + 2 * bily] == 0)
                            return true;
                    }
                    if (sach[i, j] * bily == 4)
                    {
                        for (int smerx = -1; smerx <= 1; smerx += 2)
                        {
                            for (int smery = -1; smery <= 1; smery += 2)
                            {
                                int vzdalenost = 1;
                                for (int d = 1; sach[i + d * smerx, j + d * smery] == 0; d++)
                                {
                                    vzdalenost++;
                                    return true;
                                }
                                if (sach[i + vzdalenost * smerx, j + vzdalenost * smery] == -1 * bily || sach[i + vzdalenost * smerx, j + vzdalenost * smery] == -dama * bily)
                                {
                                    for (int d = 1; sach[i + (vzdalenost + d) * smerx, j + (vzdalenost + d) * smery] == 0; d++)
                                    {
                                        return true;
                                    }
                                }
                            }
                        }
                    }
                }
            return false;
        }

        static int[,] zahrajtah(int[,] starasach, int[] tah)
        {
            int[,] novasach = new int[10, 10];
            for (int i = 0; i <= 9; i++)
                for (int j = 0; j <= 9; j++)
                    novasach[i, j] = starasach[i, j];
            int odkudx = tah[0]; int odkudy = tah[1]; int kamx = tah[2]; int kamy = tah[3];
            int figurka = novasach[odkudx, odkudy];
            bool tahni = true;
            int index = 3;
            while (tahni)
            {
                int posunx = kamx - odkudx; int posuny = kamy - odkudy;
                int smerx = znam(posunx); int smery = znam(posuny);
                for (int i = 0; i <= abs(posunx) - 1; i++)
                    novasach[odkudx + smerx * i, odkudy + smery * i] = 0;
                if (tah[index + 1] == -1)
                {
                    if (kamy == 8 && figurka == 1)
                        novasach[kamx, kamy] = dama;
                    else if (kamy == 1 && figurka == -1)
                        novasach[kamx, kamy] = -dama;
                    else novasach[kamx, kamy] = figurka;
                    tahni = false;
                }
                else
                {
                    index++;
                    odkudx = kamx; odkudy = kamy; kamx = tah[index]; kamy = tah[index + 1];
                    index++;
                }
            }
            return (novasach);
        }

        static int alfabeta(int[,] sach, int bily, int zbyvajici, int alfa, int beta)
        {
            if (zbyvajici == 0)
                return (hodnoceni(sach));
            int hodnota = MAX;
            if (bily == 1)
                hodnota = -MAX;
            int[][] tahy = generujtahy(sach, bily);
            for (int i = 0; tahy[i][0] != -1; i++)
            {
                int[] tah = new int[maxdelka];
                for (int j = 0; tahy[i][j] != -1; j++)
                {
                    tah[j] = tahy[i][j];
                    tah[j + 1] = -1;
                }
                int[,] novysach = zahrajtah(sach, tah);
                if (bily == 1)
                {
                    int hodnota2 = alfabeta(novysach, -bily, zbyvajici - 1, alfa, beta);
                    if (hodnota2 > hodnota) hodnota = hodnota2;
                    if (hodnota > alfa) alfa = hodnota;
                    if (beta <= alfa)
                        break;
                }
                else if (bily == -1)
                {
                    int hodnota2 = alfabeta(novysach, -bily, zbyvajici - 1, alfa, beta);
                    if (hodnota2 < hodnota) hodnota = hodnota2;
                    if (hodnota < beta) beta = hodnota;
                    if (beta <= alfa)
                        break;
                }
            }
            return (hodnota);
        }

        static int[] nejlepsitah(int[,] sach, int bily, int hloubka)
        {
            int[][] tahy = generujtahy(sach, bily);
            int[] nejlepsitah = new int[maxdelka];
            int nejlepsihodnota = -2 * MAX;
            if (bily == -1)
                nejlepsihodnota = 2 * MAX;
            for (int i = 0; tahy[i][0] != -1; i++)
            {
                int[] tah = new int[maxdelka];
                for (int j = 0; tahy[i][j] != -1; j++)
                {
                    tah[j] = tahy[i][j];
                    tah[j + 1] = -1;
                }
                int[,] novasach = zahrajtah(sach, tah);
                int hodnota = alfabeta(novasach, -bily, hloubka - 1, -MAX, MAX);
                if (bily == 1 && hodnota > nejlepsihodnota)
                {
                    nejlepsitah = tah;
                    nejlepsihodnota = hodnota;
                }
                else if (bily == -1 && hodnota < nejlepsihodnota)
                {
                    nejlepsitah = tah;
                    nejlepsihodnota = hodnota;
                }
            }
            return nejlepsitah;
        }

        // postavení šachovice do základního postavení
        static int[,] postavsachovnici()
        {
            int[,] sach = new int[10, 10];
            for (int i = 0; i <= 9; i++)
                for (int j = 0; j <= 9; j++)
                {
                    if (i == 0 | i == 9 | j == 0 | j == 9)
                        sach[i, j] = zed;
                    else if (j >= 1 && j <= 3 && (i + j) % 2 == 0)
                        sach[i, j] = 1;
                    else if (j >= 6 && i <= 8 && (i + j) % 2 == 0)
                        sach[i, j] = -1;
                    else
                        sach[i, j] = 0;
                }
            return (sach);
        }

        // postaví šachovnici dle libosti
        static int[,] vyplnsachovnici()
        {
            int[,] sach = new int[10, 10];
            for (int i = 0; i <= 9; i++)
                for (int j = 0; j <= 9; j++)
                {
                    if (i == 0 | i == 9 | j == 0 | j == 9)
                        sach[i, j] = zed;
                    else
                        sach[i, j] = 0;
                }

            int[] hodnoty = { 1, dama, -1, -dama };
            string[] texty = { "bílých kamenù", "bílých dam", "èerných kamenù", "èerných dam" };

            for (int i = 0; i <= 3; i++)
            {
                Console.WriteLine("Napište pozice " + texty[i] + ": ");
            Zadavani:
                string pozice = Console.ReadLine();
                for (int j = 0; j < pozice.Length; j++)
                {
                    if (j < pozice.Length - 1 && pozice[j] >= 'a' && pozice[j] <= 'h' && pozice[j + 1] >= '1' && pozice[j + 1] <= '8')
                    {
                        int sloupec = pozice[j] - 'a' + 1;
                        int radek = pozice[j + 1] - '1' + 1;
                        if ((sloupec + radek) % 2 == 0) sach[sloupec, radek] = hodnoty[i];
                        else
                        {
                            Console.WriteLine("Pozice " + pozice[j] + pozice[j + 1] + " v dámì neexistuje! Zadejte prosím pozice " + texty[i] + " znovu.");
                            goto Zadavani;
                        }
                    }
                    else if (j < pozice.Length - 1 && pozice[j] >= 'A' && pozice[j] <= 'H' && pozice[j + 1] >= '1' && pozice[j + 1] <= '8')
                    {
                        int sloupec = pozice[j] - 'A' + 1;
                        int radek = pozice[j + 1] - '1' + 1;
                        if ((sloupec + radek) % 2 == 0) sach[sloupec, radek] = hodnoty[i];
                        else
                        {
                            Console.WriteLine("Pozice " + pozice[j] + pozice[j + 1] + " v dámì neexistuje! Zadejte prosím pozice " + texty[i] + " znovu.");
                            goto Zadavani;
                        }
                    }
                    j++;
                }
            }
            return (sach);
        }

        static void tisk(int[,] sach)
        {
            Console.WriteLine("  a b c d e f g h");
            for (int j = 1; j <= 8; j++)
            {
                Console.Write(j); Console.Write(" ");
                for (int i = 1; i <= 8; i++)
                {
                    switch (sach[i, j])
                    {
                        case 1:
                            Console.Write("B");
                            break;
                        case -1:
                            Console.Write("C");
                            break;
                        case dama:
                            Console.Write("D");
                            break;
                        case -dama:
                            Console.Write("E");
                            break;
                        default:
                            if ((i + j) % 2 == 0)
                                Console.Write("_");
                            else
                                Console.Write(" ");
                            break;
                    }
                    Console.Write(' ');
                }
                Console.WriteLine();
            }
        }

        static void tisktahu(int[] tah)
        {
            for (int i = 0; tah[i] != -1; i++)
            {
                if (i % 2 == 0)
                    Console.Write(Convert.ToChar('a' + tah[i] - 1));
                else
                {
                    Console.Write(tah[i]);
                    Console.Write(" ");
                }
            }
        }

        static int tiskvsechtahu(int[][] tahy)
        {
            int pocet = 0;
            for (int i = 0; tahy[i][0] != -1; i++)
            {
                Console.Write(i + 1);
                Console.Write(") ");
                tisktahu(tahy[i]);
                Console.WriteLine();
                pocet++;
            }
            return pocet;
        }

        static void Main(string[] args)
        {
        Menu:
            Console.WriteLine("_______DÁMA_______");
            Console.WriteLine("Vyberte herní mód.");
            Console.WriteLine("A - hra dvou hráèù na jednom poèítaèi");
            Console.WriteLine("B - hra proti poèítaèi");
            Console.WriteLine("C - nalezení nejlepšího tahu");
            Console.WriteLine("Q - ukonèit program");
        Odpoved1:
            string mod = Console.ReadLine();
            if (mod == "A")
            {
                Console.WriteLine("Napište jméno bílého hráèe: ");
                string jmenobileho = Console.ReadLine();
                Console.WriteLine("Napište jméno èerného hráèe: ");
                string jmenocerneho = Console.ReadLine();
                int[,] sach = postavsachovnici();
                tisk(sach);
                int bily = 1;
                while (tahnout(sach, bily))
                {
                    if (bily == 1)
                        Console.WriteLine(jmenobileho + " je na øadì.");
                    else
                        Console.WriteLine(jmenocerneho + " je na øadì.");
                    int[][] tahy = generujtahy(sach, bily);
                    Console.WriteLine("Nabídka možných tahù je:");
                    int pocettahu = tiskvsechtahu(tahy);
                    Console.WriteLine("Vyberte si tah:");
                    int cislotahu = 1;
                    Vybirani:
                    string s = Console.ReadLine();
                    if (jecislo(s))
                        cislotahu = Convert.ToInt32(s)-1;
                    else
                    {
                        Console.WriteLine("Nejedná se o èíslo. Vyberte svùj tah znovu.");
                        goto Vybirani;
                    }
                    if (cislotahu<0 || cislotahu>=pocettahu)
                    {
                        Console.WriteLine("Nejedná se o èíslo v rozsahu. Vyberte svùj tah znovu.");
                        goto Vybirani;
                    }
                    int[] tah = tahy[cislotahu];
                    sach = zahrajtah(sach, tah);
                    Console.WriteLine("Šachovnice:");
                    tisk(sach);
                    bily *= -1;
                }
                if (bily == 1)
                {
                    Console.WriteLine(jmenocerneho + " vyhrál! Gratulace :)");
                }
                else
                    Console.WriteLine(jmenobileho + " vyhrál! Gratulace :)");
            }

            else if (mod == "B")
            {
                int[,] sach = postavsachovnici();
                int obtiznost = 1;
                Console.WriteLine("Zadejte obtížnost èíslem od 1 do 12: ");
            Obtiznost:
                string s = Console.ReadLine();
                if (jecislo(s))
                    obtiznost = Convert.ToInt32(s);
                else
                {
                    Console.WriteLine("Nejedná se o èíslo. Vyberte svùj tah znovu.");
                    goto Obtiznost;
                }
                if (obtiznost < 0 || obtiznost > maxhloubka)
                {
                    Console.WriteLine("Nejedná se o èíslo v rozsahu. Vyberte svùj tah znovu.");
                    goto Obtiznost;
                }
            Odpoved2:
                Console.WriteLine("Chcete hrát za bílé? A/N");
                string b = Console.ReadLine();
                int hrac = 0;
                if (b == "A") hrac = 1;
                else if (b == "N") hrac = -1;
                else
                {
                    Console.WriteLine("Neplatná odpovìï.");
                    goto Odpoved2;
                }
                Console.WriteLine("Šachovnice:");
                tisk(sach);
                int bily = 1;
                while (tahnout(sach, bily))
                {
                    if (bily == hrac)
                    {
                        Console.WriteLine("Jste na øadì.");
                        int[][] tahy = generujtahy(sach, bily);
                        Console.WriteLine("Nabídka možných tahù je:");
                        int pocettahu = tiskvsechtahu(tahy);
                        Console.WriteLine("Vyberte si tah:");
                        int cislotahu = 1;
                    Vybirani:
                        string s2 = Console.ReadLine();
                        if (jecislo(s2))
                            cislotahu = Convert.ToInt32(s2) - 1;
                        else
                        {
                            Console.WriteLine("Nejedná se o èíslo. Vyberte svùj tah znovu.");
                            goto Vybirani;
                        }
                        if (cislotahu < 0 || cislotahu >= pocettahu)
                        {
                            Console.WriteLine("Nejedná se o èíslo v rozsahu. Vyberte svùj tah znovu.");
                            goto Vybirani;
                        }
                        int[] tah = tahy[cislotahu];
                        sach = zahrajtah(sach, tah);
                        Console.WriteLine();
                        Console.WriteLine("Šachovnice:");
                        tisk(sach);
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine("Tah poèítaèe");
                        int[] tah = nejlepsitah(sach, bily, obtiznost);
                        Thread.Sleep(3000);
                        tisktahu(tah);
                        sach = zahrajtah(sach, tah);
                        Console.WriteLine();
                        Console.WriteLine("Šachovnice:");
                        tisk(sach);
                        Console.WriteLine();
                        Thread.Sleep(2000);
                    }
                    bily *= -1;
                }
                if (bily != hrac)
                {
                    Console.WriteLine("Vyhrál jste! Gratulace :)");
                }
                else
                    Console.WriteLine("Rozsekali jsme Vás.");
            }

            else if (mod == "C")
            {
                int[,] sach = vyplnsachovnici();
                Console.WriteLine("Hraje bílý? A/N");
                int bily = 0;
            Odpoved2:
                string b = Console.ReadLine();
                if (b == "A") bily = 1;
                else if (b == "N") bily = -1;
                else
                {
                    Console.WriteLine("Neplatná odpovìï.");
                    goto Odpoved2;
                }
                Console.WriteLine("Šachovnice:");
                tisk(sach);
                Console.WriteLine();
                Console.WriteLine("Napište hloubku prohledávání");
                int hloubka = Convert.ToInt32(Console.ReadLine());
                int[] tah = nejlepsitah(sach, bily, hloubka);
                Console.WriteLine();
                Console.Write("Nejlepší tah:");
                tisktahu(tah);
            }
            else if (mod != "Q")
            {
                Console.WriteLine("Neplatná odpovìï.");
                goto Odpoved1;
            }
            if (mod!="Q")
            {
                Console.WriteLine();
                Console.WriteLine("Chcete jít do hlavního menu? A/N");
            Odpoved:
                string odpoved = Console.ReadLine();
                if (odpoved == "A")
                    goto Menu;
                else if (odpoved != "N")
                {
                    Console.WriteLine("Neplatná odpovìï.");
                    goto Odpoved;
                }
            }
            int[,] sach2 = vyplnsachovnici();
            int[][] tahy2 = generujtahy(sach2, 1);
            int pocet = tiskvsechtahu(tahy2);
            Console.Read();
        }
    }
}

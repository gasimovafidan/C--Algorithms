namespace Algorithms
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Iki ededin cemi
            //1. Iki eded daxil olunur. Hemin ededlerin cemi:
            //Console.Write("Birinci ededi daxil edin:");
            //int a= int.Parse(Console.ReadLine());
            //Console.Write("Ikinci ededi daxil edin:");
            //int b= int.Parse(Console.ReadLine());
            //int sum = a + b;
            //Console.WriteLine($"Cem:{sum}");
            #endregion

            #region Duzbucaqlinin sahesi ve perimetri
            //2.Duzbucaqlinin eni ve uzunlugunu daxil edin. Sahe ve perimetri hesablayib ekranda gosterin.
            //Console.Write("Eni daxil edin:");
            //int a= int.Parse(Console.ReadLine());
            //Console.Write("Uzunlugu daxil edin:");
            //int b= int.Parse(Console.ReadLine());
            //int sahe = a * b;
            //int pm = (a + b) * 2;
            //Console.WriteLine($"Sahe:{sahe}, Perimetr:{pm}");
            #endregion

            #region Musbet ucreqemli eded daxil edin. Tam bolme ve qaliq ile reqemlerinin cemini hesablayin
            //Console.Write("Eded daxil edin:");
            //int n = int.Parse(Console.ReadLine());
            //if (n < 100 || n > 999) Console.WriteLine("Eded musbet ve ucreqemli  olmalidir!");
            //else
            //{
            //    int a = n / 100;
            //    int b = (n / 10) % 10;
            //    int c = n % 10;
            //    int sum = a + b + c;
            //    Console.WriteLine($"Cem:{sum}");
            //}

            #endregion

            #region Verilmiş n tam ədədinin həm 3-ə, həm də 7-yə qalıqsız bölünüb-bölünmədiyini müəyyən edib ekranda gosterin
            //Console.Write("Eded daxil edin:");
            //int n=int.Parse(Console.ReadLine());
            //if (n % 3 == 0 && n % 7 == 0) Console.WriteLine("Eded 3-e ve 7-e bolunur!");
            //else Console.WriteLine("Eded 3-e ve 7-e bolunmur!");
            #endregion

            #region n və m tam ədədləri verilir. Hər iki ədəd cütdürsə, onların cəmini hesablayıb ekranda göstərin.Əks halda, “Hər iki ədəd cüt deyil”
            //Console.Write("n ededini daxil edin:");
            //int n= int.Parse(Console.ReadLine());
            //Console.Write("m ededini daxil edin:");
            //int m= int.Parse(Console.ReadLine());
            //if(n%2==0 && m % 2 == 0)
            //{
            //    int sum = n + m;
            //    Console.WriteLine($"Cem:{sum}");
            //}
            //else Console.WriteLine("Her iki eded cut deyil!");
            #endregion

            #region Verilmiş n və m tam ədədləri (n < m) arasındakı tək ədədlərin sayını tapıb ekranda göstərin. nvə m sərhədlərini hesaba daxil etməyin.
            //Console.Write("n ededini daxil edin:");
            //int n= int.Parse(Console.ReadLine());
            //Console.Write("m ededini daxil edin:");
            //int m= int.Parse(Console.ReadLine());
            //int count = 0;
            //for(int i = n + 1; i < m; i++)
            //{
            //    if (i % 2 != 0)
            //    {
            //        count++;
            //    }
            //}
            //Console.WriteLine($"Tek ededlerin sayi:{count}");
            #endregion

            #region Verilmiş n tam ədədinin həm 2-yə, həm də 5-ə qalıqsız bölünüb-bölünmədiyini müəyyən edib nəticəni ekranda göstərin.
            //Console.Write("Ededi daxil edin:");
            //int n= int.Parse(Console.ReadLine());
            //if(n%2==0 && n%5==0) Console.WriteLine("Eded 2-e ve 5-e bolunur!");
            //else Console.WriteLine("Eded 2-e ve 5-e bolunmur!");
            #endregion

            #region n və m tam ədədləri verilir. Hər iki ədəd təkdirsə, onların hasilini hesablayıb ekranda göstərin.Əks halda, “Hər iki ədəd tək deyil” yazısını göstərin.
            //Console.Write("n ededini daxil edin:");
            //int n= int.Parse(Console.ReadLine());
            //Console.Write("m ededini daxil edin:");
            //int m= int.Parse(Console.ReadLine());
            //if(n%2!=0 && m % 2 != 0)
            //{
            //    int p = n * m;
            //    Console.WriteLine($"Hasil:{p}");
            //}
            //else Console.WriteLine("Her ikisi tek deyil!");
            #endregion

            #region Verilmiş n və m tam ədədləri (n < m) arasındakı cüt ədədlərin cəmini hesablayıb ekranda göstərin.n və m sərhədlərini hesaba daxil etməyin.
            //Console.Write("n ededini daxil edin:");
            //int n= int.Parse(Console.ReadLine());
            //Console.Write("m ededini daxil edin:");
            //int m = int.Parse(Console.ReadLine());
            //int sum = 0;
            //for(int i= n+1;i< m;i++)
            //{
            //    if(i%2==0)
            //    {
            //        sum= sum+i;
            //    }

            //}
            //Console.WriteLine($"Cem:{sum}");
            #endregion

            #region Mehsulun qiymetini ve alicinin verdiyi pulu daxil edin. Pul kifayetdirse qaytarilacaq meblegi eks halda catismayan meblegi ekranda goster
            //Console.Write("Mehsulun qiymetini daxil edin:");
            //double price= double.Parse(Console.ReadLine());
            //Console.Write("Alicinin verdiyi pul:");
            //double money= double.Parse(Console.ReadLine());
            //if (money >= price)
            //{
            //    double a = money - price;
            //    Console.WriteLine($"Qaytarilacaq mebleg:{a}");
            //}
            //else
            //{
            //    double b = price - money;
            //    Console.WriteLine($"Catismayan mebleg:{b}");
            //}

            #endregion

            #region Yasi daxil edin. Yas 12-den azdirsa, bilet 5 manat, eks halda 8 manatdir. Biletin qiymetini ekranda gosterin
            //Console.Write("Yasi daxil edin:");
            //int age= int.Parse(Console.ReadLine());
            //if(age<0) Console.WriteLine("Yasi duzgun daxil edin!");
            //else if (age < 12)
            //{
            //    Console.WriteLine("Bilet 5 AZN-dir");
            //}
            //else
            //{
            //    Console.WriteLine("Bilet 8 AZN-dir");
            //}
            #endregion

            #region 0-100 arasinda bal daxil edin. Bal 51 ve ya daha coxdursa, "Kecdi", eks halda "Kesildi" yazisini gosterin
            //Console.Write("0-100 arasinda bal daxil edin:");
            //int score= int.Parse(Console.ReadLine());
            //if(score<0 && score > 100)
            //{
            //    Console.WriteLine("Bali duzgun daxil edin!");
            //}
            //else if (score >= 51)
            //{
            //    Console.WriteLine("Kecdi");
            //}
            //else Console.WriteLine("Kesildi");
            #endregion

            #region Sifarisin meblegini daxil edin. Mebleg 50 manat ve ya daha coxdursa catdirilma pulsuzdur. Eks halda 5 manat elave edin. Yekun meblegi gosterin
            //Console.Write("Sifaris meblegini daxil edin:");
            //int price= int.Parse(Console.ReadLine());
            //if(price < 0 )
            //{
            //    Console.WriteLine("Meblegi duzgun daxil edin!");
            //}
            //else if(price>=50) Console.WriteLine($"Catdirilma pulsuzdur. Yekun mebleg:{price}");
            //else
            //{
            //    price = price + 5;
            //    Console.WriteLine($"Catdirilma ucun +5 AZN. Yekun mebleg:{price}");
            //}
            #endregion

            #region Tam eded daxil edin. Ededin musbet, menfi ve ya 0 oldugunu mueyyen edib ekranda gosterin.
            //Console.Write("Eded daxil edin:");
            //int n= int.Parse(Console.ReadLine());
            //if( n<0 ) Console.WriteLine("Eded menfidir");
            //else if(n>0) Console.WriteLine("Eded musbetdir");
            //else Console.WriteLine("Eded 0-dir");
            #endregion

            #region Musbet n tam ededini daxil edin. Dovrden istifade ederek 1-den n-e qeder ededleri cap edin. Her 2 serhed daxildir
            //Console.Write("Eded daxil edin:");
            //int n = int.Parse(Console.ReadLine());
            //Console.WriteLine("-------------------------");
            //for(int i=1;i<=n;i++)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Musbet n tam ededi daxil edin. Dovrden istifade ederek 1-den n-e qeder butun tam ededlerin cemini hesabla. Her 2 serhed daxil
            //Console.Write("Eded daxil edin:");
            //int n= int.Parse(Console.ReadLine());
            //int sum = 0;
            //if(n<0) Console.WriteLine("Eded musbet olmalidir!");
            //else
            //{
            //    for (int i = 1; i <= n; i++)
            //    {
            //        sum += i;
            //    }
            //Console.WriteLine("------------------");
            //Console.WriteLine(sum);
            //}
            #endregion

            #region Bir tam eded daxil edin. Onun 1-den 10-a qeder ededlere vurulmasinin neticelerini ekranda gosterin
            //Console.Write("Eded daxil edin");
            //int n= int.Parse(Console.ReadLine());
            //Console.WriteLine("--------------");
            //for(int i=1;i<=10;i++)
            //{
            //    int p = n * i;
            //    Console.WriteLine(p);
            //}
            #endregion

            #region 7 gunun her biri ucun oxunan sehife sayini novbe ile daxil edin. Hefte erzinde oxunan sehifelerin umumi sayini hesablayib gosterin
            //int sum = 0;
            //for (int i = 1; i <= 7; i++)
            //{
            //    Console.Write($"{i}-ci gun oxunan sehife sayini daxil edin:");
            //    int page= int.Parse( Console.ReadLine() );
            //    while (page<0)
            //    {
            //        Console.WriteLine("Sehife sayini duzgun daxil edin!");
            //        Console.Write($"{i}-ci gun oxunan sehife sayini yeniden daxil edin:");
            //        page= int.Parse( Console.ReadLine() );
            //    }
            //    sum += page;

            //}
            //Console.WriteLine($"Heftelik oxunan umumi sehife sayi:{sum}");
            #endregion

            #region Musbet n tam ededini daxil edin. n-den 1-e qeder ededleri azalan sira ile cap edin
            //Console.Write("Eded daxil edin:");
            //int n= int.Parse(Console.ReadLine());
            //if( n<=0 ) Console.WriteLine("Ededi duzgun daxil edin");
            //else
            //{
            //    Console.WriteLine("-----------------");
            //    for(int i = n; i >= 1; i--)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            #endregion

            #region Telebe sayini sonra her telebenin 0-100 arasi balini daxin edin.51 ve daha yuxari olanlar kecir digerleri kesilir. Kecen ve kesilen telebelerin sayini cap edin
            //Console.Write("Telebe sayini daxil edin:");
            //int n= int.Parse(Console.ReadLine());
            //while (n <= 0)
            //{
            //    Console.Write("Telebe sayini duzgun daxil edin:");
            //    n= int.Parse(Console.ReadLine());
            //}
            //int passed = 0;
            //int failed= 0;
            //for(int i = 1; i <= n; i++)
            //{
            //    Console.Write($"{i}-ci telebenin balini daxil edin:");
            //    int score= int.Parse(Console.ReadLine()) ;
            //    while (score<0 || score>100)
            //    {
            //        Console.WriteLine("Bal 0-100 araliginda olmalidir!");
            //        Console.Write($"{i}-ci telebenin balini yeniden daxil edin:");
            //        score= int.Parse(Console.ReadLine()) ;
            //    }
            //    if (score >= 51)
            //    {
            //        passed++;
            //    }
            //    else
            //    {
            //        failed++;
            //    }
            //}
            //Console.WriteLine("-----------------");
            //Console.WriteLine($"Kecen telebelerin sayi:{passed}");
            //Console.WriteLine($"Kesilen telebelerin sayi:{failed}");

            #endregion

            #region Musbet n sayda eded novbe ile daxil edilir ve onlardan yalniz musbet olanlarin cemi tapilir.
            //Console.Write("Eded daxil edin:");
            //int n= int.Parse(Console.ReadLine());
            //while (n <= 0)
            //{
            //    Console.Write("Ededi duzgun daxil edin:");
            //    n = int.Parse(Console.ReadLine());
            //}
            //int sum = 0;
            //for(int i=1;i<=n;i++)
            //{
            //    Console.Write($"{i}-ci ededi daxil edin:");
            //    int num= int.Parse(Console.ReadLine());
            //    if (num > 0)
            //    {
            //        sum += num;
            //    }
            //}
            //Console.WriteLine($"Cem:{sum}");
            #endregion

            #region Musbet tam ededi daxil edin tam qaliq ve bolmeden istifade ederek reqemleri tersine duzun ve neticeni gosterin
            //Console.Write("Musbet tam ededi daxil edin:");
            //int n= int.Parse(Console.ReadLine());
            //while(n<=0)
            //{
            //    Console.Write("Musbet tam ededi duzgun daxil edin:");
            //    n = int.Parse(Console.ReadLine());
            //}
            //int reverse = 0;
            //while (n > 0)
            //{
            //    int a = n % 10;
            //    reverse= reverse*10 + a;
            //    n = n / 10;

            //}
            //Console.WriteLine("---------------");
            //Console.WriteLine(reverse);
            #endregion

            #region Musbet n tam ededini daxil edin. Fibonacci ardicilliginin ilk n ededini gosterin. 
            //Console.Write("Ededi daxil edin:");
            //int n= int.Parse(Console.ReadLine());
            //while (n <= 0)
            //{
            //    Console.Write("Musbet tam ededi duzgun daxil edin:");
            //    n = int.Parse(Console.ReadLine());
            //}
            //int a = 0;
            //int b = 1;
            //int c;
            //for (int i = 1; i <=n; i++)
            //{
            //    Console.WriteLine(a);
            //    c = a + b;
            //    a = b;
            //    b = c;
            //}
            #endregion

            #region Əvvəlcə neçə ədəd daxil ediləcəyini bildirən müsbət n tam ədədini, sonra həmin n sayda tam ədədi daxil edin. Ən böyük qiyməti tapın. Alqoritm bütün ədədlər mənfi olduqda da düzgün işləməlidir.
            //Console.Write("Daxil edilecek eded sayi:");
            //int n= int.Parse(Console.ReadLine());
            //while (n <= 0)
            //{
            //    Console.WriteLine("Eded sayi musbet olmalidir! Yeniden daxil edin:");
            //    n = int.Parse(Console.ReadLine());
            //}
            //Console.Write("1-ci ededi daxil edin:");
            //int num= int.Parse(Console.ReadLine());
            //int max = num;
            //for(int i = 2; i <= n; i++)
            //{
            //    Console.Write($"{i}-ci ededi daxil edin:");
            //    num= int.Parse(Console.ReadLine());
            //    if (num > max)
            //    {
            //        max= num;
            //    }
            //}
            //Console.WriteLine(max);
            #endregion

            #region Müsbət tam ədədləri bir-bir daxil edin. Cəm 100-ə çatdıqda və ya 100-ü keçdikdə girişi dayandırın. Yekun cəmi və qəbul edilən ədədlərin sayını göstərin. Sıfır və mənfi ədədləri qəbul etməyin.
            //int sum = 0;
            //int count = 0;
            //while (sum < 100)
            //{
            //    Console.Write("Musbet eded daxil edin:");
            //    int num= int.Parse(Console.ReadLine());
            //    if (num <= 0)
            //    {
            //        Console.WriteLine("Eded menfi ve ya 0 ola bilmez");
            //    }
            //    else
            //    {
            //        sum += num;
            //        count++;
            //    }
            //}
            //Console.WriteLine($"Cem:{sum}");
            //Console.WriteLine($"Say:{count}");

            #endregion

            #region Düzgün şifrə Code123 qəbul edin. İstifadəçiyə ən çox 3 cəhd verin. Şifrə düzgün daxil edilərsə, "Giriş uğurludur" göstərib alqoritmi dayandırın. Üç uğursuz cəhddən sonra "Giriş bloklandı" göstərin.
            //string password = "Code123";
            //int attempt = 0;
            //while (attempt < 3)
            //{
            //    Console.Write("Sifreni daxil edin:");
            //    string enteredPassword=Console.ReadLine();
            //    if (enteredPassword == password)
            //    {
            //        Console.WriteLine("Giris ugurludur!");
            //        break;
            //    }
            //    else
            //    {
            //        attempt++;
            //    if (attempt < 3)
            //    {
            //        Console.WriteLine("Sifre yanlisdir! Yeniden cehd edin");
            //    }
            //    }

            //}
            //if( attempt == 3)
            //{
            //    Console.WriteLine("Giris bloklandi");
            //}
            #endregion
        }
    }
}

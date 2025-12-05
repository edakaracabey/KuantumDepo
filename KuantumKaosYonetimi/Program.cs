using System;
using System.Collections.Generic;
using System.Linq;

namespace KuantumKaosYonetimi
{
    // ÖZEL EXCEPTION
    public class KuantumCokusuException : Exception
    {
        public KuantumCokusuException(string nesneId)
            : base($"KUANTUM ÇÖKÜŞÜ: Nesne {nesneId} patladı.")
        {
        }
    }

    // IKritik - sadece tehlikeli nesneler için
    public interface IKritik
    {
        void AcilDurumSogutmasi();
    }

    // Soyut ana sınıf
    public abstract class KuantumNesnesi
    {
        public string ID { get; }

        // Kapsülleme: stabilite 0..100 arasında tutulur
        private double _stabilite;
        public double Stabilite
        {
            get => _stabilite;
            protected set
            {
                // dışarıdan 100'den büyük veya 0'dan küçük ayarlamayı engelle (clamp)
                if (value > 100) _stabilite = 100;
                else if (value < 0) _stabilite = 0;
                else _stabilite = value;
            }
        }

        private int _tehlikeSeviyesi;
        public int TehlikeSeviyesi
        {
            get => _tehlikeSeviyesi;
            protected set
            {
                if (value < 1) _tehlikeSeviyesi = 1;
                else if (value > 10) _tehlikeSeviyesi = 10;
                else _tehlikeSeviyesi = value;
            }
        }

        protected KuantumNesnesi(string id, double baslangicStabilite, int tehlike)
        {
            ID = id;
            Stabilite = baslangicStabilite;
            TehlikeSeviyesi = tehlike;
        }

        // Alt sınıflar kendi analizini uygular
        public abstract void AnalizEt();

        // Durum bilgisi verilmesi (polimorfik çağrı)
        public virtual string DurumBilgisi()
        {
            return $"ID: {ID} | Stabilite: {Stabilite:0.##}% | Tehlike: {TehlikeSeviyesi}";
        }

        // Koruyucu yardımcı metot: stabilite azalt ve çökmeyi kontrol et
        protected void ReduceStabilityAndCheck(double amount)
        {
            Stabilite -= amount;
            Console.WriteLine($"-> {ID} stabilitesi {amount} azaldı. (Yeni: {Stabilite:0.##}%)");
            if (Stabilite <= 0)
            {
                throw new KuantumCokusuException(ID);
            }
        }

        // Koruyucu yardımcı: stabiliteyi arttır (sıfırdan büyük hale getirmek için kullanışlı)
        protected void IncreaseStability(double amount)
        {
            double onceki = Stabilite;
            Stabilite += amount;
            Console.WriteLine($"-> {ID} stabilitesi {Stabilite - onceki:0.##} arttı. (Yeni: {Stabilite:0.##}%)");
        }
    }

    // Somut sınıflar
    public class VeriPaketi : KuantumNesnesi
    {
        public VeriPaketi(string id, double baslangicStabilite)
            : base(id, baslangicStabilite, tehlike: 1)
        { }

        public override void AnalizEt()
        {
            // Sıradan veri: stabilite sadece 5 düşer.
            Console.WriteLine("Veri içeriği okundu.");
            ReduceStabilityAndCheck(5);
        }
    }

    public class KaranlikMadde : KuantumNesnesi, IKritik
    {
        public KaranlikMadde(string id, double baslangicStabilite)
            : base(id, baslangicStabilite, tehlike: 8)
        { }

        public override void AnalizEt()
        {
            // Tehlikeli: stabilite 15 düşer
            Console.WriteLine("Karanlık madde analizi gerçekleştiriliyor...");
            ReduceStabilityAndCheck(15);
        }

        public void AcilDurumSogutmasi()
        {
            // +50 stabilite, max 100
            Console.WriteLine($"Acil soğutma uygulanıyor ({ID})...");
            IncreaseStability(50);
        }
    }

    public class AntiMadde : KuantumNesnesi, IKritik
    {
        public AntiMadde(string id, double baslangicStabilite)
            : base(id, baslangicStabilite, tehlike: 10)
        { }

        public override void AnalizEt()
        {
            // Çok tehlikeli: stabilite 25 düşer ve özel uyarı
            Console.WriteLine("Evrenin dokusu titriyor...");
            ReduceStabilityAndCheck(25);
        }

        public void AcilDurumSogutmasi()
        {
            Console.WriteLine($"Acil soğutma uygulanıyor ({ID})...");
            IncreaseStability(50);
        }
    }

    class Program
    {
        static Random rng = new Random();

        static void Main(string[] args)
        {
            var envanter = new List<KuantumNesnesi>();

            Console.WriteLine("=== KUANTUM KAOS YÖNETİM SİSTEMİ ===");
            try
            {
                while (true)
                {
                    Console.WriteLine();
                    Console.WriteLine("KUANTUM AMBARI KONTROL PANELİ");
                    Console.WriteLine("1. Yeni Nesne Ekle (Rastgele Veri/Karanlık Madde/Anti Madde üretir)");
                    Console.WriteLine("2. Tüm Envanteri Listele (Durum Raporu)");
                    Console.WriteLine("3. Nesneyi Analiz Et (ID isteyerek)");
                    Console.WriteLine("4. Acil Durum Soğutması Yap (Sadece IKritik olanlar için!)");
                    Console.WriteLine("5. Çıkış");
                    Console.Write("Seçiminiz: ");

                    string secim = Console.ReadLine()?.Trim();
                    Console.WriteLine();

                    switch (secim)
                    {
                        case "1":
                            var yeni = UretRastgeleNesne();
                            envanter.Add(yeni);
                            Console.WriteLine($"Yeni nesne oluşturuldu: {yeni.DurumBilgisi()}");
                            break;

                        case "2":
                            if (!envanter.Any())
                            {
                                Console.WriteLine("Envanter boş.");
                            }
                            else
                            {
                                Console.WriteLine("=== Envanter Durum Raporu ===");
                                foreach (var nesne in envanter)
                                {
                                    // Polimorfizm: hepsinin DurumBilgisi() çağrılıyor
                                    Console.WriteLine(nesne.DurumBilgisi());
                                }
                            }
                            break;

                        case "3":
                            Console.Write("Analiz edilecek nesnenin ID'si: ");
                            string idAnaliz = Console.ReadLine()?.Trim();
                            var hedef = envanter.FirstOrDefault(n => n.ID.Equals(idAnaliz, StringComparison.OrdinalIgnoreCase));
                            if (hedef == null)
                            {
                                Console.WriteLine("Böyle bir ID bulunamadı.");
                            }
                            else
                            {
                                // Analiz et - eğer KuantumCokusu olursa, ReduceStabilityAndCheck içinde exception fırlatılır.
                                hedef.AnalizEt();
                            }
                            break;

                        case "4":
                            Console.Write("Soğutulacak nesnenin ID'si: ");
                            string idSogut = Console.ReadLine()?.Trim();
                            var hedefSogut = envanter.FirstOrDefault(n => n.ID.Equals(idSogut, StringComparison.OrdinalIgnoreCase));
                            if (hedefSogut == null)
                            {
                                Console.WriteLine("Böyle bir ID bulunamadı.");
                            }
                            else
                            {
                                // Type checking: sadece IKritik olabilir
                                if (hedefSogut is IKritik kritik)
                                {
                                    kritik.AcilDurumSogutmasi();
                                }
                                else
                                {
                                    Console.WriteLine("Bu nesne soğutulamaz!");
                                }
                            }
                            break;

                        case "5":
                            Console.WriteLine("Program sonlandırılıyor. Güvenli çıkış yapılıyor...");
                            return;

                        default:
                            Console.WriteLine("Geçersiz seçim. Tekrar deneyin.");
                            break;
                    }
                }
            }
            catch (KuantumCokusuException ex)
            {
                Console.WriteLine();
                Console.WriteLine(new string('=', 40));
                Console.WriteLine("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
                Console.WriteLine($"Hata: {ex.Message}");
                Console.WriteLine(new string('=', 40));
                // Programı sonlandır
                return;
            }
            catch (Exception ex)
            {
                // Diğer beklenmeyen hataları yakala ama görevde sıradan runtime hatalardan kaçınmaya çalışıyoruz.
                Console.WriteLine("Beklenmeyen bir hata oluştu: " + ex.Message);
            }
        }

        // Yardımcı: rastgele bir nesne üretir
        static KuantumNesnesi UretRastgeleNesne()
        {
            // Tür seçimi: 0 -> VeriPaketi, 1 -> KaranlikMadde, 2 -> AntiMadde
            int tur = rng.Next(0, 3);
            string id = Guid.NewGuid().ToString().Split('-')[0].ToUpper();

            // Başlangıç stabilitesi rastgele, ama çok düşük olmamalı. 30..100 arası seçelim.
            double baslangicStab = rng.Next(30, 101);

            switch (tur)
            {
                case 0:
                    return new VeriPaketi($"VP-{id}", baslangicStab);
                case 1:
                    return new KaranlikMadde($"KM-{id}", baslangicStab);
                default:
                    return new AntiMadde($"AM-{id}", baslangicStab);
            }
        }
    }
}
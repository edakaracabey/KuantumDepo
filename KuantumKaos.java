import java.util.*;

// === ÖZEL EXCEPTION ===
class KuantumCokusuException extends Exception {
    public KuantumCokusuException(String nesneId) {
        super("KUANTUM ÇÖKÜŞÜ: Nesne " + nesneId + " patladı!");
    }
}

// === INTERFACE ===
interface IKritik {
    void acilDurumSogutmasi();
}

// === ABSTRACT ANA SINIF ===
abstract class KuantumNesnesi {

    private String id;
    private double stabilite;   // 0-100 arası
    private int tehlikeSeviyesi; // 1-10

    public KuantumNesnesi(String id, double stabilite, int tehlikeSeviyesi) {
        this.id = id;
        setStabilite(stabilite);
        setTehlikeSeviyesi(tehlikeSeviyesi);
    }

    public String getId() {
        return id;
    }

    public double getStabilite() {
        return stabilite;
    }

    public void setStabilite(double stabilite) {
        if (stabilite > 100) this.stabilite = 100;
        else if (stabilite < 0) this.stabilite = 0;
        else this.stabilite = stabilite;
    }

    public int getTehlikeSeviyesi() {
        return tehlikeSeviyesi;
    }

    public void setTehlikeSeviyesi(int tehlikeSeviyesi) {
        if (tehlikeSeviyesi < 1) this.tehlikeSeviyesi = 1;
        else if (tehlikeSeviyesi > 10) this.tehlikeSeviyesi = 10;
        else this.tehlikeSeviyesi = tehlikeSeviyesi;
    }

    // Soyut metot
    public abstract void analizEt() throws KuantumCokusuException;

    public String durumBilgisi() {
        return "ID: " + id + " | Stabilite: " + stabilite + "% | Tehlike: " + tehlikeSeviyesi;
    }

    // Stabilite düşür ve çöküş kontrolü
    protected void reduceStability(double amount) throws KuantumCokusuException {
        setStabilite(getStabilite() - amount);
        System.out.println("-> " + id + " stabilitesi -" + amount + " düştü (Yeni: " + getStabilite() + ")");

        if (getStabilite() <= 0) {
            throw new KuantumCokusuException(id);
        }
    }

    // Stabilite arttır
    protected void increaseStability(double amount) {
        double onceki = getStabilite();
        setStabilite(onceki + amount);
        System.out.println("-> " + id + " stabilitesi +" + (getStabilite() - onceki) + " arttı (Yeni: " + getStabilite() + ")");
    }
}

// === SOMUT SINIFLAR ===

class VeriPaketi extends KuantumNesnesi {

    public VeriPaketi(String id, double stab) {
        super(id, stab, 1);
    }

    @Override
    public void analizEt() throws KuantumCokusuException {
        System.out.println("Veri içeriği okundu.");
        reduceStability(5);
    }
}

class KaranlikMadde extends KuantumNesnesi implements IKritik {

    public KaranlikMadde(String id, double stab) {
        super(id, stab, 8);
    }

    @Override
    public void analizEt() throws KuantumCokusuException {
        System.out.println("Karanlık madde analizi yapılıyor...");
        reduceStability(15);
    }

    @Override
    public void acilDurumSogutmasi() {
        System.out.println("Acil soğutma uygulanıyor (" + getId() + ")");
        increaseStability(50);
    }
}

class AntiMadde extends KuantumNesnesi implements IKritik {

    public AntiMadde(String id, double stab) {
        super(id, stab, 10);
    }

    @Override
    public void analizEt() throws KuantumCokusuException {
        System.out.println("Evrenin dokusu titriyor...");
        reduceStability(25);
    }

    @Override
    public void acilDurumSogutmasi() {
        System.out.println("Acil soğutma uygulanıyor (" + getId() + ")");
        increaseStability(50);
    }
}

// === ANA PROGRAM ===

public class KuantumKaos {

    static Random rnd = new Random();

    public static void main(String[] args) {

        ArrayList<KuantumNesnesi> envanter = new ArrayList<>();
        Scanner scan = new Scanner(System.in);

        System.out.println("=== KUANTUM KAOS YÖNETİM SİSTEMİ ===");

        try {
            while (true) {
                System.out.println();
                System.out.println("1. Yeni Nesne Ekle");
                System.out.println("2. Envanteri Listele");
                System.out.println("3. Nesneyi Analiz Et");
                System.out.println("4. Acil Soğutma Uygula");
                System.out.println("5. Çıkış");
                System.out.print("Seçiminiz: ");

                String secim = scan.nextLine();

                switch (secim) {

                    case "1":
                        KuantumNesnesi yeni = rastgeleNesneUret();
                        envanter.add(yeni);
                        System.out.println("Yeni Nesne Eklendi: " + yeni.durumBilgisi());
                        break;

                    case "2":
                        if (envanter.isEmpty()) {
                            System.out.println("Envanter boş!");
                        } else {
                            System.out.println("=== Envanter Raporu ===");
                            for (KuantumNesnesi n : envanter) {
                                System.out.println(n.durumBilgisi());
                            }
                        }
                        break;

                    case "3":
                        System.out.print("Analiz edilecek ID: ");
                        String id = scan.nextLine();

                        KuantumNesnesi hedef = bul(envanter, id);
                        if (hedef == null) {
                            System.out.println("ID bulunamadı!");
                        } else {
                            hedef.analizEt(); // exception atabilir
                        }
                        break;

                    case "4":
                        System.out.print("Soğutulacak ID: ");
                        String id2 = scan.nextLine();

                        KuantumNesnesi hedef2 = bul(envanter, id2);
                        if (hedef2 == null) {
                            System.out.println("ID bulunamadı!");
                        } else {
                            if (hedef2 instanceof IKritik kritikNesne) {
                                kritikNesne.acilDurumSogutmasi();
                            } else {
                                System.out.println("Bu nesne soğutulamaz!");
                            }
                        }
                        break;

                    case "5":
                        System.out.println("Güvenli çıkış yapılıyor...");
                        return;

                    default:
                        System.out.println("Geçersiz seçim!");
                }
            }

        } catch (KuantumCokusuException e) {
            System.out.println();
            System.out.println("=======================================");
            System.out.println("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
            System.out.println(e.getMessage());
            System.out.println("=======================================");
        }
    }

    // Kullanışlı yardımcı metot
    static KuantumNesnesi bul(ArrayList<KuantumNesnesi> list, String id) {
        for (KuantumNesnesi n : list) {
            if (n.getId().equalsIgnoreCase(id)) return n;
        }
        return null;
    }

    // Rastgele nesne üretir
    static KuantumNesnesi rastgeleNesneUret() {
        int tur = rnd.nextInt(3); // 0,1,2

        String id = UUID.randomUUID().toString().split("-")[0].toUpperCase();
        double stab = rnd.nextInt(70) + 30; // 30–100

        return switch (tur) {
            case 0 -> new VeriPaketi("VP-" + id, stab);
            case 1 -> new KaranlikMadde("KM-" + id, stab);
            default -> new AntiMadde("AM-" + id, stab);
        };
    }
}
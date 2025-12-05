import uuid
import random
from abc import ABC, abstractmethod

# ============================
#   ÖZEL EXCEPTION SINIFI
# ============================
class KuantumCokusuException(Exception):
    def init(self, nesne_id):
        super().init(f"KUANTUM ÇÖKÜŞÜ: Nesne {nesne_id} patladı!")


# ============================
#   INTERFACE BENZERİ YAPI
# ============================
class IKritik(ABC):
    @abstractmethod
    def acil_durum_sogutmasi(self):
        pass


# ============================
#   ABSTRACT ANA SINIF
# ============================
class KuantumNesnesi(ABC):
    
    def init(self, id, stabilite, tehlike_seviyesi):
        self._id = id
        self.stabilite = stabilite
        self.tehlike_seviyesi = tehlike_seviyesi

    # Encapsulation
    @property
    def id(self):
        return self._id

    @property
    def stabilite(self):
        return self._stabilite

    @stabilite.setter
    def stabilite(self, value):
        if value < 0:
            self._stabilite = 0
        elif value > 100:
            self._stabilite = 100
        else:
            self._stabilite = value

    @property
    def tehlike_seviyesi(self):
        return self._tehlike

    @tehlike_seviyesi.setter
    def tehlike_seviyesi(self, value):
        if value < 1:
            self._tehlike = 1
        elif value > 10:
            self._tehlike = 10
        else:
            self._tehlike = value

    # Soyut metot
    @abstractmethod
    def analiz_et(self):
        pass

    # Durum bilgisi
    def durum_bilgisi(self):
        return f"ID: {self.id} | Stabilite: {self.stabilite}% | Tehlike: {self.tehlike_seviyesi}"

    # Stabilite azalt - çöküş kontrolü
    def reduce_stability(self, amount):
        self.stabilite -= amount
        print(f"-> {self.id} stabilitesi -{amount} düştü (Yeni: {self.stabilite})")

        if self.stabilite <= 0:
            raise KuantumCokusuException(self.id)

    # Stabilite artır
    def increase_stability(self, amount):
        eski = self.stabilite
        self.stabilite += amount
        print(f"-> {self.id} stabilitesi +{self.stabilite - eski} arttı (Yeni: {self.stabilite})")


# ============================
#   SOMUT SINIFLAR
# ============================

class VeriPaketi(KuantumNesnesi):
    def init(self, id, stabilite):
        super().init(id, stabilite, 1)

    def analiz_et(self):
        print("Veri içeriği okundu.")
        self.reduce_stability(5)


class KaranlikMadde(KuantumNesnesi, IKritik):
    def init(self, id, stabilite):
        super().init(id, stabilite, 8)

    def analiz_et(self):
        print("Karanlık madde analizi yapılıyor...")
        self.reduce_stability(15)

    def acil_durum_sogutmasi(self):
        print(f"Acil soğutma uygulanıyor ({self.id})")
        self.increase_stability(50)


class AntiMadde(KuantumNesnesi, IKritik):
    def init(self, id, stabilite):
        super().init(id, stabilite, 10)

    def analiz_et(self):
        print("Evrenin dokusu titriyor...")
        self.reduce_stability(25)

    def acil_durum_sogutmasi(self):
        print(f"Acil soğutma uygulanıyor ({self.id})")
        self.increase_stability(50)


# ============================
#   YARDIMCI FONKSİYONLAR
# ============================

def rastgele_nesne_uret():
    tur = random.randint(0, 2)
    id = str(uuid.uuid4()).split("-")[0].upper()
    stabilite = random.randint(30, 100)

    if tur == 0:
        return VeriPaketi("VP-" + id, stabilite)
    elif tur == 1:
        return KaranlikMadde("KM-" + id, stabilite)
    else:
        return AntiMadde("AM-" + id, stabilite)


def bul(envanter, id):
    for n in envanter:
        if n.id.lower() == id.lower():
            return n
    return None


# ============================
#   ANA OYUN DÖNGÜSÜ
# ============================

def main():
    envanter = []

    print("=== KUANTUM KAOS YÖNETİM SİSTEMİ - PYTHON ===")

    try:
        while True:
            print("\n1. Yeni Nesne Ekle")
            print("2. Envanteri Listele")
            print("3. Nesneyi Analiz Et")
            print("4. Acil Soğutma Uygula")
            print("5. Çıkış")
            secim = input("Seçiminiz: ")

            if secim == "1":
                yeni = rastgele_nesne_uret()
                envanter.add(yeni)
                print("Yeni Nesne Eklendi:", yeni.durum_bilgisi())

            elif secim == "2":
                if not envanter:
                    print("Envanter boş!")
                else:
                    print("=== ENVANTER ===")
                    for n in envanter:
                        print(n.durum_bilgisi())

            elif secim == "3":
                id = input("Analiz edilecek ID: ")
                hedef = bul(envanter, id)

                if hedef:
                    hedef.analiz_et()
                else:
                    print("ID bulunamadı!")

            elif secim == "4":
                id = input("Soğutulacak ID: ")
                hedef = bul(envanter, id)

                if hedef:
                    if isinstance(hedef, IKritik):
                        hedef.acil_durum_sogutmasi()
                    else:
                        print("Bu nesne soğutulamaz!")
                else:
                    print("ID bulunamadı!")

            elif secim == "5":
                print("Güvenli çıkış yapılıyor...")
                break

            else:
                print("Geçersiz seçim!")

    except KuantumCokusuException as e:
        print("\n=====================================")
        print("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...")
        print(e)
        print("=====================================")


# Program başlangıcı
if __name__ == "__main__":
    main()

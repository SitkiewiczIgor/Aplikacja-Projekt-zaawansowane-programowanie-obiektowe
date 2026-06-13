import asyncio
from abc import ABC, abstractmethod
from typing import TypeVar, Generic, List, Callable

# ==========================================
# 7. Interfejsy / Abstrakcja
# ==========================================
class IControllable(ABC):
    """Interfejs dla wszystkich urządzeń inteligentnego domu."""
    @abstractmethod
    def operate(self) -> str:
        pass

# ==========================================
# 1. Klasy
# ==========================================
class SmartDevice(IControllable):
    
    # 4. Statyczne (Zmienna klasowa i metoda klasowa)
    _total_devices_registered = 0

    @classmethod
    def get_total_devices(cls) -> int:
        return cls._total_devices_registered

    # 2. Konstruktory
    def __init__(self, name: str, power_usage_watts: int):
        self._name = name
        self._power_usage = power_usage_watts
        self._is_on = False
        SmartDevice._total_devices_registered += 1

    # ==========================================
    # 3. Właściwości (Properties)
    # ==========================================
    @property
    def name(self) -> str:
        return self._name

    @property
    def is_on(self) -> bool:
        return self._is_on

    @is_on.setter
    def is_on(self, value: bool):
        self._is_on = value

    # 6. Polimorfizm (Metoda przygotowana do nadpisania)
    def operate(self) -> str:
        stan = "włączone" if self.is_on else "wyłączone"
        return f"[{self.name}] Urządzenie jest {stan}. Zużycie: {self._power_usage}W."

    # ==========================================
    # 10. Przeciążanie operatorów
    # ==========================================
    def __add__(self, other) -> int:
        """Pozwala na sumowanie zużycia prądu urządzeń za pomocą operatora '+'"""
        if isinstance(other, SmartDevice):
            return self._power_usage + other._power_usage
        return NotImplemented

# ==========================================
# 5. Dziedziczenie
# ==========================================
class SmartThermostat(SmartDevice):
    def __init__(self, name: str, power_usage_watts: int, target_temp: float):
        super().__init__(name, power_usage_watts)
        self.target_temp = target_temp

    # 6. Polimorfizm (Nadpisanie zachowania metody)
    def operate(self) -> str:
        stan = "włączone" if self.is_on else "wyłączone"
        return f"[{self.name}] Termostat {stan}. Cel: {self.target_temp}°C."

# ==========================================
# 8. Typy ogólne / Kolekcje (Generics)
# ==========================================
T = TypeVar('T', bound=SmartDevice)

class SmartHomeHub(Generic[T]):
    def __init__(self, home_name: str):
        self.home_name = home_name
        self._devices: List[T] = [] # Kolekcja (Lista)
        
        # 9. Delegacje / Zdarzenia (Callbacki)
        self.on_device_added_event: List[Callable[[str], None]] = []

    def add_device(self, device: T):
        self._devices.append(device)
        # Wywołanie zdarzenia po dodaniu urządzenia
        for callback in self.on_device_added_event:
            callback(device.name)

    # ==========================================
    # 3. Indeksatory (Indexers)
    # W Pythonie jest to metoda magiczna __getitem__
    # ==========================================
    def __getitem__(self, index: int) -> T:
        return self._devices[index]
    
    def __len__(self) -> int:
        return len(self._devices)

# ==========================================
# 9. Delegacje - funkcja zwrotna (Callback)
# ==========================================
def log_device_event(device_name: str):
    print(f"ZDARZENIE SYSTEMOWE: Nowe urządzenie '{device_name}' zostało pomyślnie podłączone do Huba.")

# ==========================================
# 11. Programowanie asynchroniczne
# ==========================================
async def update_firmware(device: SmartDevice, download_time: int):
    """Symulacja asynchronicznej aktualizacji oprogramowania urządzenia."""
    print(f"[{device.name}] Rozpoczynam pobieranie aktualizacji...")
    await asyncio.sleep(download_time) # Asynchroniczne oczekiwanie
    print(f"[{device.name}] Aktualizacja zakończona sukcesem!")

# ==========================================
# 12. Refleksja
# ==========================================
def inspect_device_reflection(obj):
    """Dynamicznie odczytuje właściwości i metody obiektu w czasie działania programu."""
    print(f"\n--- REFLEKSJA: Inspektor obiektu '{type(obj).__name__}' ---")
    for attr in dir(obj):
        if not attr.startswith('_'): # Odfiltrowujemy prywatne i wbudowane
            val = getattr(obj, attr)
            if callable(val):
                print(f"-> Zidentyfikowano metodę: {attr}()")
            else:
                print(f"-> Zidentyfikowano stan/pole: {attr} = {val}")

# ==========================================
# Główna asynchroniczna pętla programu
# ==========================================
async def main():
    print("--- INICJALIZACJA INTELIGENTNEGO DOMU ---")
    
    # 8. Utworzenie Huba z użyciem Typów ogólnych
    hub = SmartHomeHub[SmartDevice]("Mój Dom")
    
    # 9. Podpięcie delegacji pod zdarzenie
    hub.on_device_added_event.append(log_device_event)

    # 1. & 2. Klasy i konstruktory
    lamp = SmartDevice("Lampa Salon", 15)
    thermostat = SmartThermostat("Termostat Sypialnia", 1200, 21.5)

    # 4. Użycie metod statycznych
    print(f"Zarejestrowano urządzeń w sieci: {SmartDevice.get_total_devices()}")

    # 3. Użycie właściwości (Properties)
    lamp.is_on = True
    thermostat.is_on = True

    # Dodanie do kolekcji z uruchomieniem delegacji (Zdarzenia)
    hub.add_device(lamp)
    hub.add_device(thermostat)

    # 3. Użycie Indeksatora
    print(f"\nPierwsze urządzenie na liście (Indeksator): {hub[0].name}")

    # 6. Polimorfizm & 7. Abstrakcja (operowanie na wspólnej metodzie z interfejsu)
    print("\n--- STATUS URZĄDZEŃ (Polimorfizm) ---")
    for i in range(len(hub)):
        print(hub[i].operate())

    # 10. Przeciążanie operatorów
    total_power = lamp + thermostat
    print(f"\nŁączny pobór mocy (Przeciążony operator +): {total_power}W")

    # 12. Refleksja (Dynamiczna analiza)
    inspect_device_reflection(thermostat)

    # 11. Programowanie asynchroniczne (Aktualizacja równoległa)
    print("\n--- AKTUALIZACJE ASYNCHRONICZNE ---")
    task1 = asyncio.create_task(update_firmware(lamp, 2))
    task2 = asyncio.create_task(update_firmware(thermostat, 1))
    
    # Wykonaj zadania współbieżnie
    await asyncio.gather(task1, task2)
    print("Wszystkie procesy zakończone.")

if __name__ == "__main__":
    asyncio.run(main())
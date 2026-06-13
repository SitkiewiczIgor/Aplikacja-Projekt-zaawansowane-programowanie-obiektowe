using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;

namespace SmartHomeSimulator
{
    // ==========================================
    // 7. Interfejsy / Abstrakcja
    // ==========================================
    public interface IControllable
    {
        string Operate();
    }

    // ==========================================
    // 1. Klasy
    // ==========================================
    // Klasa jest również abstrakcyjna, by wymusić używanie dziedziczenia
    public abstract class SmartDevice : IControllable
    {
        // ==========================================
        // 4. Statyczne
        // ==========================================
        public static int TotalDevicesRegistered { get; private set; } = 0;

        // Chronione właściwości - widoczne tylko dla klas dziedziczących
        protected int PowerUsageWatts { get; set; }

        // ==========================================
        // 3. Właściwości
        // ==========================================
        public string Name { get; private set; }
        public bool IsOn { get; set; }

        // ==========================================
        // 2. Konstruktory
        // ==========================================
        public SmartDevice(string name, int powerUsageWatts)
        {
            Name = name;
            PowerUsageWatts = powerUsageWatts;
            IsOn = false;
            TotalDevicesRegistered++;
        }

        // ==========================================
        // 6. Polimorfizm (metoda oznaczona jako virtual)
        // ==========================================
        public virtual string Operate()
        {
            string state = IsOn ? "włączone" : "wyłączone";
            return $"[{Name}] Urządzenie jest {state}. Zużycie: {PowerUsageWatts}W.";
        }

        // ==========================================
        // 10. Przeciążanie operatorów
        // ==========================================
        public static int operator +(SmartDevice a, SmartDevice b)
        {
            return a.PowerUsageWatts + b.PowerUsageWatts;
        }
    }

    // ==========================================
    // 5. Dziedziczenie
    // ==========================================
    public class SmartThermostat : SmartDevice
    {
        public double TargetTemp { get; set; }

        // Wywołanie konstruktora klasy bazowej: base(...)
        public SmartThermostat(string name, int powerUsageWatts, double targetTemp) 
            : base(name, powerUsageWatts)
        {
            TargetTemp = targetTemp;
        }

        // ==========================================
        // 6. Polimorfizm (nadpisanie metody)
        // ==========================================
        public override string Operate()
        {
            string state = IsOn ? "włączone" : "wyłączone";
            return $"[{Name}] Termostat {state}. Cel: {TargetTemp}°C.";
        }
    }

    // Dodatkowa klasa dla różnorodności
    public class SmartLamp : SmartDevice
    {
        public SmartLamp(string name, int powerUsageWatts) : base(name, powerUsageWatts) { }
    }

    // ==========================================
    // 8. Typy ogólne / Kolekcje
    // ==========================================
    // "where T : SmartDevice" to ograniczenie typu generycznego
    public class SmartHomeHub<T> where T : SmartDevice
    {
        public string HomeName { get; private set; }
        private List<T> _devices = new List<T>();

        // ==========================================
        // 9. Delegacje / Zdarzenia
        // ==========================================
        public delegate void DeviceAddedHandler(string deviceName);
        public event DeviceAddedHandler OnDeviceAdded;

        public SmartHomeHub(string homeName)
        {
            HomeName = homeName;
        }

        public void AddDevice(T device)
        {
            _devices.Add(device);
            // Bezpieczne wywołanie zdarzenia (tylko jeśli ktoś subskrybuje)
            OnDeviceAdded?.Invoke(device.Name);
        }

        // ==========================================
        // 3. Indeksatory
        // ==========================================
        public T this[int index]
        {
            get { return _devices[index]; }
        }

        public int Count => _devices.Count;
    }

    class Program
    {
        // ==========================================
        // 9. Funkcja obsługująca zdarzenie
        // ==========================================
        static void LogDeviceEvent(string deviceName)
        {
            Console.WriteLine($"ZDARZENIE SYSTEMOWE: Nowe urządzenie '{deviceName}' zostało pomyślnie podłączone do Huba.");
        }

        // ==========================================
        // 11. Programowanie asynchroniczne
        // ==========================================
        static async Task UpdateFirmwareAsync(SmartDevice device, int delaySeconds)
        {
            Console.WriteLine($"[{device.Name}] Rozpoczynam pobieranie aktualizacji...");
            await Task.Delay(delaySeconds * 1000); // Asynchroniczne oczekiwanie
            Console.WriteLine($"[{device.Name}] Aktualizacja zakończona sukcesem!");
        }

        // ==========================================
        // 12. Refleksja
        // ==========================================
        static void InspectDeviceReflection(object obj)
        {
            Type type = obj.GetType();
            Console.WriteLine($"\n--- REFLEKSJA: Inspektor obiektu '{type.Name}' ---");
            
            Console.WriteLine("Właściwości:");
            foreach (PropertyInfo prop in type.GetProperties())
            {
                Console.WriteLine($"-> {prop.Name} = {prop.GetValue(obj)}");
            }

            Console.WriteLine("Metody:");
            // Pobieramy tylko publiczne metody zadeklarowane bezpośrednio w klasie
            foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                // Ignorujemy automatyczne metody tworzone przez właściwości (np. get_Name)
                if (!method.IsSpecialName)
                {
                    Console.WriteLine($"-> {method.Name}()");
                }
            }
        }

        // ==========================================
        // Główna funkcja - również asynchroniczna
        // ==========================================
        static async Task Main(string[] args)
        {
            Console.WriteLine("--- INICJALIZACJA INTELIGENTNEGO DOMU (C#) ---");

            // 8. Typy ogólne
            var hub = new SmartHomeHub<SmartDevice>("Mój Dom");

            // 9. Subskrypcja zdarzenia (podpięcie delegata)
            hub.OnDeviceAdded += LogDeviceEvent;

            // 1. & 2. Klasy i konstruktory
            var lamp = new SmartLamp("Lampa Salon", 15);
            var thermostat = new SmartThermostat("Termostat Sypialnia", 1200, 21.5);

            // 4. Składowe statyczne
            Console.WriteLine($"Zarejestrowano urządzeń w systemie: {SmartDevice.TotalDevicesRegistered}");

            // 3. Właściwości
            lamp.IsOn = true;
            thermostat.IsOn = true;

            // Dodawanie do kolekcji (wywoła event logujący)
            hub.AddDevice(lamp);
            hub.AddDevice(thermostat);

            // 3. Indeksatory
            Console.WriteLine($"\nPierwsze urządzenie na liście (Indeksator): {hub[0].Name}");

            // 6. Polimorfizm & 7. Interfejsy
            Console.WriteLine("\n--- STATUS URZĄDZEŃ (Polimorfizm) ---");
            for (int i = 0; i < hub.Count; i++)
            {
                Console.WriteLine(hub[i].Operate());
            }

            // 10. Przeciążanie operatorów
            int totalPower = lamp + thermostat;
            Console.WriteLine($"\nŁączny pobór mocy (Przeciążony operator +): {totalPower}W");

            // 12. Refleksja
            InspectDeviceReflection(thermostat);

            // 11. Programowanie asynchroniczne
            Console.WriteLine("\n--- AKTUALIZACJE ASYNCHRONICZNE ---");
            Task task1 = UpdateFirmwareAsync(lamp, 2);
            Task task2 = UpdateFirmwareAsync(thermostat, 1);

            // Współbieżne oczekiwanie na zakończenie obu zadań
            await Task.WhenAll(task1, task2);
            
            Console.WriteLine("Wszystkie procesy zakończone.");
        }
    }
}

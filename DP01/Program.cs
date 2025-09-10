using System.Diagnostics.Metrics;

namespace DP01
{
    
    internal class Program
    {
        static void Main(string[] args)
        {
            var player = new Player(100);

            var healthBar = new HealthBar();
            var log = new CombatLog();

            // Registrera lyssnarna
            player.AddListener(healthBar);
            player.AddListener(log);

            // Ändra hälsa – alla lyssnare reagerar
            player.ChangeHealth(-20);
            player.ChangeHealth(+10);
        }
    }

    public interface IHealthListener
    {
        void OnHealthChanged(int newHealth);
    }

    public class Player
    {
        private List<IHealthListener> _listeners = new List<IHealthListener>();
        private int _health;

        public Player(int initialHealth)
        {
            _health = initialHealth;
        }

        public void AddListener(IHealthListener listener)
        {
            _listeners.Add(listener);
        }

        public void ChangeHealth(int amount)
        {
            _health += amount;
            NotifyListeners();
        }

        // Meddelar alla registrerade lyssnare om ny hälsa
        private void NotifyListeners()
        {
            foreach (var listener in _listeners)
            {
                listener.OnHealthChanged(_health);
            }
        }
    }

    public class HealthBar : IHealthListener
    {
        public void OnHealthChanged(int newHealth)
        {
            Console.WriteLine($"[HealthBar] Uppdaterad hälsa: {newHealth}");
        }
    }

    public class CombatLog : IHealthListener
    {
        public void OnHealthChanged(int newHealth)
        {
            Console.WriteLine($"[CombatLog] Spelarens hälsa ändrades till {newHealth}");
        }
    }
}
//Observer Pattern.
//Låter ett objekt (subject) notifiera andra objekt (observers) automatiskt när dess tillstånd ändras,
//utan att objekten är hårt kopplade till varandra.
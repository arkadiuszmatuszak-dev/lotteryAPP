using System.Collections.Generic;
using System.Linq;

namespace LotteryApp.Models
{
    public class LotteryModel
    {
        private readonly Random _random = new Random();
        private HashSet<int> _drawnNumbers = new HashSet<int>();
        
        public int MaxNumber { get; set; } = 20;
        public List<int> DrawnNumbers => _drawnNumbers.OrderBy(x => x).ToList();
        public int? LastDrawnNumber { get; private set; }
        public bool IsPoolEmpty => _drawnNumbers.Count >= MaxNumber;
        public string Message { get; private set; } = string.Empty;

        public bool DrawNumber()
        {
            if (MaxNumber < 1)
            {
                Message = "Numer maksymalny musi być większy od 0";
                return false;
            }

            if (IsPoolEmpty)
            {
                Message = "Wszystkie numery zostały już wylosowane!";
                return false;
            }

            int availableNumbers = MaxNumber - _drawnNumbers.Count;
            int randomIndex = _random.Next(0, availableNumbers);
            
            // Znajdź numer, który nie został jeszcze wylosowany
            int currentIndex = 0;
            for (int number = 1; number <= MaxNumber; number++)
            {
                if (!_drawnNumbers.Contains(number))
                {
                    if (currentIndex == randomIndex)
                    {
                        _drawnNumbers.Add(number);
                        LastDrawnNumber = number;
                        Message = string.Empty; // Usuwamy komunikat o wylosowaniu
                        return true;
                    }
                    currentIndex++;
                }
            }

            return false;
        }

        public void Reset()
        {
            _drawnNumbers.Clear();
            LastDrawnNumber = null;
            Message = "Losowanie zostało zresetowane";
        }

        public void SetMaxNumber(int maxNumber)
        {
            if (maxNumber != MaxNumber)
            {
                MaxNumber = maxNumber;
                Reset();
            }
        }
    }
}
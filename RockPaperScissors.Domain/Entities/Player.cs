using System;
using System.Collections.Generic;
using System.Text;

namespace RockPaperScissors.Domain.Entities
{
    public class Player
    {
        public Guid Id { get; set; }
        public string FullName { get; private set; }

        private Player() { }

        // Constructor público para crear jugadores
        public Player(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("El nombre no puede estar vacío.", nameof(fullName));

            Id = Guid.NewGuid();
            FullName = fullName.Trim();
        }
    }
}

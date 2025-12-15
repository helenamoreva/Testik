using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

class Programm
{
    static void Main(string[] args)
    {
        Console.WriteLine("Тест пройден");
    }
}

namespace MathAndStringTests
{
    /// Класс для базовых математических операций
    public class MathOperations
    {
        public int AbsoluteValue(int number) => Math.Abs(number);
    }

  
    // Тесты для базовых математических операций
    public class MathOperationsTests
    {
        private readonly MathOperations _mathOps = new MathOperations();       
        // ЗАДАНИЕ 8: Абсолютное значение 
        [Fact]
        public void Nomer8()
        {
            // Arrange
            int number = -42;
            int expected = 42;

            // Act
            int result = _mathOps.AbsoluteValue(number);

            // Assert
            Assert.Equal(expected, result);
        }

    }
}

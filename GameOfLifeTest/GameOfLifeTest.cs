using System.Data;
using AwesomeAssertions;

namespace GameOfLifeTest;

public class UnitTest1
{
    [Fact]
    public void Si_InicializoUnTablero2x2_Debe_TenerUnaDimension2X2()
    {
        var tablero = new Tablero(new bool[2,2]);

        tablero.TieneDimension(2,2).Should().BeTrue();

    }
}

public class Tablero
{
    public Tablero(bool[,] dimension)
    {
        
    }

    public bool TieneDimension(int fila, int columna)
    {
        return true;
    }


}
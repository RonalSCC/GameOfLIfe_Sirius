using System.Data;
using AwesomeAssertions;

namespace GameOfLifeTest;

public class UnitTest1
{
    [Fact]
    public void Si_InicializoUnTablero2x2_Debe_TenerUnaDimension2X2()
    {
        var tablero = new GameOfLife(new bool[2, 2]);

        tablero.TieneDimension(2, 2).Should().BeTrue();
    }

    [Fact]
    public void Si_InicializoUnTableroDe2x2_NoDebe_TenerUnaDimensionDe3x3()
    {
        var tablero = new GameOfLife(new bool[2, 2]);

        tablero.TieneDimension(3, 3).Should().BeFalse();
    }

    [Fact]
    public void Si_ElTableroDe1X1ConCelulasMuertas_Debe_RetornarQueNoEstaViva()
    {
        var juego = new GameOfLife(new bool[1, 1]);

        juego.EstaViva(0, 0).Should().BeFalse();
    }
}

public class GameOfLife
{
    private const int _dimensionFilas = 0;
    private const int _dimensionColumnas = 1;
    private bool[,] _board;

    public GameOfLife(bool[,] board)
    {
        _board = board;
    }

    public bool TieneDimension(int fila, int columna)
    {
        return _board.GetLength(_dimensionFilas) == fila && _board.GetLength(_dimensionColumnas) == columna;
    }


    public bool EstaViva(int fila, int columna)
    {
        return false;
    }
}
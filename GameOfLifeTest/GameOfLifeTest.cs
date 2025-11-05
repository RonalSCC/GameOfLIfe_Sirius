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

    [Fact]
    public void Si_ElTableroDe1X1ConCelulasVivas_Debe_RetornarQueEstaViva()
    {
        var tablero = new bool[1, 1];
        tablero[0, 0] = true;
        var juego = new GameOfLife(tablero);
        juego.EstaViva(0, 0).Should().BeTrue();
    }

    [Fact]
    public void Si_ElTableroEs1X1YLaCelulaEstaVivaEnSuProximaGeneracion_Debe_EstarMuerta()
    {
        var tablero = new bool[1, 1];
        tablero[0, 0] = true;
        var juego = new GameOfLife(tablero);

        juego.NextGeneration();

        juego.EstaViva(0, 0).Should().BeFalse();
    }

    [Fact]
    public void Si_TableroEsDe1x1YValidoCelulaeEnPosicion22_Debe_EstarMuerta()
    {
        var tablero = new bool[1, 1];
        var juego = new GameOfLife(tablero);

        juego.NextGeneration();

        juego.EstaViva(2, 2).Should().BeFalse();
    }

    [Fact]
    public void Si_TableroEsDe1x1YValidoCelulaeEnPosicionmenos10_Debe_EstarMuerta()
    {
        var tablero = new bool[1, 1];
        var juego = new GameOfLife(tablero);

        juego.NextGeneration();

        juego.EstaViva(-1, 0).Should().BeFalse();
    }

    [Fact]
    public void Si_TableroEsDe1X1YValidoLaCelulaEnPosicion21_Debe_EstarMuerta()
    {
        var juego = new GameOfLife(new bool[1, 1]);
        juego.EstaViva(2, 1).Should().BeFalse();
    }

    [Fact]
    public void Si_ElTableroEsDe1X1YValidoElEstadoDeLaCelulaEn0Menos1_Debe_EstarMuerta()
    {
        var juego = new GameOfLife(new bool[1, 1]);

        juego.EstaViva(0, -1).Should().BeFalse();
    }

    [Fact]
    public void Si_UnaCelulaMuertaTieneTresVecinasVivas_Debe_EstarVivaEnlaSiguienteGeneracion()
    {
        var board = new[,]
        {
            { true, true },
            { false, true }
        };
        var juego = new GameOfLife(board);

        juego.NextGeneration();

        juego.EstaViva(1, 0).Should().BeTrue();
    }


    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(1, 1)]
    public void
        Si_UnaCelulaMuertaEnTablero2x2TieneTresVecinasVivas_Deben_EstarTodasLasCelulasVivasEnLaSiguienteGeneracion(
            int fila,
            int columna)
    {
        var board = new[,]
        {
            { true, true },
            { true, true }
        };
        board[fila, columna] = false;
        var juego = new GameOfLife(board);

        juego.NextGeneration();


        juego.EstaViva(0, 0).Should().BeTrue();
        juego.EstaViva(0, 1).Should().BeTrue();
        juego.EstaViva(1, 0).Should().BeTrue();
        juego.EstaViva(1, 1).Should().BeTrue();
    }

    [Fact]
    public void
        Si_UnaCelulaVivaEstaEnUnTableroDe2X2YTieneTresVecinasMuertas_Debe_EstarTodasMuertasEnLaSiguienteGeneracion()
    {
        var board = new[,]
        {
            { false, false },
            { true, false }
        };

        var juego = new GameOfLife(board);

        juego.NextGeneration();

        juego.EstaViva(0, 0).Should().BeFalse();
        juego.EstaViva(0, 1).Should().BeFalse();
        juego.EstaViva(1, 0).Should().BeFalse();
        juego.EstaViva(1, 1).Should().BeFalse();
    }

    [Fact]
    public void
        Si_UnaCelulaVivaEstaEnUnTableroDe2X2EnLaPosicion11_Debe_TenerTodasLasCelulasMuertasEnLaSiguienteGeneracion()
    {
        var board = new[,]
        {
            { false, false },
            { false, true }
        };
        var juego = new GameOfLife(board);

        juego.NextGeneration();

        juego.EstaViva(0, 0).Should().BeFalse();
        juego.EstaViva(0, 1).Should().BeFalse();
        juego.EstaViva(1, 0).Should().BeFalse();
        juego.EstaViva(1, 1).Should().BeFalse();
    }

    [Fact]
    public void
        Si_UnaCelulaVivaEstaEnUnTableroDe2X2EnLaPosicion01_Debe_TenerTodasLasCelulasMuertasEnLaSiguienteGeneracion()
    {
        var board = new[,]
        {
            { false, true },
            { false, false }
        };
        var juego = new GameOfLife(board);

        juego.NextGeneration();

        juego.EstaViva(0, 0).Should().BeFalse();
        juego.EstaViva(0, 1).Should().BeFalse();
        juego.EstaViva(1, 0).Should().BeFalse();
        juego.EstaViva(1, 1).Should().BeFalse();
    }

    [Fact]
    public void Si_UnaCelulaVivaEstaEnUnTableroDe2X2EnLaPosicion00_Debe_TenerTodasLasCelulasMuertasEnLaSiguienteGeneracion()
    {
        var board = new[,]
        {
            { true, false },
            { false, false }
        };
        var juego = new GameOfLife(board);

        juego.NextGeneration();

        juego.EstaViva(0, 0).Should().BeFalse();
        juego.EstaViva(0, 1).Should().BeFalse();
        juego.EstaViva(1, 0).Should().BeFalse();
        juego.EstaViva(1, 1).Should().BeFalse();
    }
}
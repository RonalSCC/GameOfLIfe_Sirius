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


    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(1, 1)]
    public void
        Si_UnaCelulaVivaEstaEnUnTableroDe2X2EnCualquierPosicion_Debe_TenerTodasLasCelulasMuertasEnLaSiguienteGeneracion(
            int fila, int columna)
    {
        var board = new[,]
        {
            { false, false },
            { false, false }
        };
        board[fila, columna] = true;
        var juego = new GameOfLife(board);

        juego.NextGeneration();

        juego.EstaViva(0, 0).Should().BeFalse();
        juego.EstaViva(0, 1).Should().BeFalse();
        juego.EstaViva(1, 0).Should().BeFalse();
        juego.EstaViva(1, 1).Should().BeFalse();
    }

    [Fact]
    public void
        Si_EnUnTableroDe3x3EnLaPosicion11LaCelulaEstaMuertaYTiene3CelulasVecinasVivasEnLasPosiciones12_21_22_Debe_EstarVivaEnSuSiguienteGeneracion()
    {
        var board = new[,]
        {
            { false, false, false },
            { false, false, true },
            { false, true, true }
        };
        var juego = new GameOfLife(board);

        juego.NextGeneration();

        juego.EstaViva(1, 1).Should().BeTrue();
    }

    [Fact]
    public void Si_EnUnTableroDe1X3TodaslasCelulasEstanVivas_Debe_EnLaSiguienteGeneracionSobrevivirUnicamenteLaCelula01()
    {
        var board = new[,]
        {
            { true, true, true },
        };
        var juego = new GameOfLife(board);
        juego.NextGeneration();

        juego.EstaViva(0, 0).Should().BeFalse();
        juego.EstaViva(0, 1).Should().BeTrue();
        juego.EstaViva(0, 2).Should().BeFalse();
    }

    [Fact]
    public void Si_EnUnTableroDe3X1TodasLasCelulasEstanVivas_Debe_EnLaSiguienteGeneracionSobrevivirUnicamenteLaCelula10()
    {
        var board = new[,]
        {
            {true},
            {true},
            {true},
        };
        
        var juego = new GameOfLife(board);
        juego.NextGeneration();

        juego.EstaViva(0, 0).Should().BeFalse();
        juego.EstaViva(1, 0).Should().BeTrue();
        juego.EstaViva(2, 0).Should().BeFalse();
    }

    [Fact]
    public void Si_EnUnTableroDe3X3ConTresCelulasVivasEnLasPosiciones11_12_22_Debe_EnLaSiguienteGeneracionRevivirLaCelulaEnPosicion_21()
    {
        var board = new[,]
        {
            { false, false, false },
            { false, true, true },
            { false, false, true }
        };
        var juego = new GameOfLife(board);
        
        juego.NextGeneration();

        juego.EstaViva(0, 0).Should().BeFalse();
        juego.EstaViva(0, 1).Should().BeFalse();
        juego.EstaViva(0, 2).Should().BeFalse();
        juego.EstaViva(1, 0).Should().BeFalse();
        juego.EstaViva(1, 1).Should().BeTrue();
        juego.EstaViva(1, 2).Should().BeTrue();
        juego.EstaViva(2, 0).Should().BeFalse();
        juego.EstaViva(2, 1).Should().BeTrue();
        juego.EstaViva(2, 2).Should().BeTrue();
    }

    [Fact]
    public void Si_EnUnTableroDe3X3UnaCelulaConMasDeTresVecinosVivos_Debe_MorirEnLaSiguienteGeneracion()
    {
        var board = new[,]
        {
            { true, true, false },
            { true, true, false },
            { true, false, false }
        };
        var juego = new GameOfLife(board);
        
        juego.NextGeneration();
        
        
        juego.EstaViva(0, 0).Should().BeTrue();
        juego.EstaViva(0, 1).Should().BeTrue();
        juego.EstaViva(1, 0).Should().BeFalse();
        juego.EstaViva(1, 1).Should().BeFalse();
        juego.EstaViva(2, 0).Should().BeTrue();
        juego.EstaViva(2, 1).Should().BeTrue();
        
    }

    [Fact]
    public void Si_UnaCelulaEnUnTablero3X3TieneUnicamenteDosCelulasVecinasVivas_Debe_VivirEnLaSiguienteGeneracion()
    {
        var board = new[,]
        {
            { false, false, false },
            { false, true, false },
            { true, false, true }
        };
        var juego = new GameOfLife(board);
        
        juego.NextGeneration();
        
        juego.EstaViva(0, 0).Should().BeFalse();
        juego.EstaViva(0, 1).Should().BeFalse();
        juego.EstaViva(0, 2).Should().BeFalse();
        
        juego.EstaViva(1, 0).Should().BeFalse();
        juego.EstaViva(1, 1).Should().BeTrue();
        juego.EstaViva(1, 2).Should().BeFalse();
        
        juego.EstaViva(2, 0).Should().BeFalse();
        juego.EstaViva(2, 1).Should().BeTrue();
        juego.EstaViva(2, 2).Should().BeFalse();
        
        
    }

    [Fact]
    public void EscenarioDeDosGeneraciones()
    {
        var board = new[,]
        {
            { false, true, false },
            { true, true, true },
            { false, true, false }
        };
        var juego = new GameOfLife(board);
        juego.NextGeneration();
        juego.NextGeneration();
        
        
        juego.EstaViva(0, 0).Should().BeTrue();
        juego.EstaViva(0, 1).Should().BeFalse();
        juego.EstaViva(0, 2).Should().BeTrue();
        
        juego.EstaViva(1, 0).Should().BeFalse();
        juego.EstaViva(1, 1).Should().BeFalse();
        juego.EstaViva(1, 2).Should().BeFalse();
        
        juego.EstaViva(2, 0).Should().BeTrue();
        juego.EstaViva(2, 1).Should().BeFalse();
        juego.EstaViva(2, 2).Should().BeTrue();
        
    }


    [Fact]
    public void EscenarioDeOchoGeneraciones()
    {
        var board = new[,]
        {
            { false, true, false },
            { false, true, false },
            { false, true, false }
        };
        var juego = new GameOfLife(board);
        juego.NextGeneration();
        juego.NextGeneration();
        juego.NextGeneration();
        juego.NextGeneration();
        juego.NextGeneration();
        juego.NextGeneration();
        juego.NextGeneration();
        juego.NextGeneration();
        
        
        juego.EstaViva(0, 0).Should().BeFalse();
        juego.EstaViva(0, 1).Should().BeTrue();
        juego.EstaViva(0, 2).Should().BeFalse();
        
        juego.EstaViva(1, 0).Should().BeFalse();
        juego.EstaViva(1, 1).Should().BeTrue();
        juego.EstaViva(1, 2).Should().BeFalse();
        
        juego.EstaViva(2, 0).Should().BeFalse();
        juego.EstaViva(2, 1).Should().BeTrue();
        juego.EstaViva(2, 2).Should().BeFalse();
    }
}
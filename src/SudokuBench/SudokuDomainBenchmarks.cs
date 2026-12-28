using BenchmarkDotNet.Attributes;
using TheSingularityWorkshop.Experiences.LogicPuzzles;
using TheSingularityWorkshop.Services;

namespace TheSingularityWorkshop.Benchmarks.GUI.SudokuBench;

/// <summary>
/// Measures the current Experiences-owned Sudoku domain and the exact WebPage service
/// adapter compiled against that domain source. No browser or GUI rendering is included.
/// </summary>
[MemoryDiagnoser]
public class SudokuDomainBenchmarks
{
    [Params(42, 20261214)]
    public int Seed { get; set; }

    private SudokuPuzzleDefinition _definition = null!;
    private SudokuGame _game = null!;
    private SudokuPlayerExperienceService _player = null!;
    private SudokuCellId _emptyCell;
    private int _legalSymbol;

    [GlobalSetup]
    public void Setup()
    {
        _definition = SudokuPuzzleDefinition.CreateVariant(Seed);
        _game = new SudokuGame(_definition);
        _player = new SudokuPlayerExperienceService();
        var index = Enumerable.Range(0, 81).First(i => _definition.Givens[i] == 0);
        _emptyCell = new SudokuCellId(index / 9, index % 9);
        _legalSymbol = _game.CandidatesAt(_emptyCell)[0].Value;
    }

    [Benchmark]
    public SudokuPuzzleDefinition CreateVariant() => SudokuPuzzleDefinition.CreateVariant(Seed);

    [Benchmark]
    public bool VerifyUniqueSolution() => _definition.HasUniqueSolution();

    [Benchmark]
    public SudokuGame CreateGame() => new(_definition);

    [Benchmark]
    public IReadOnlyList<SudokuSymbolId> CandidatesAt() => _game.CandidatesAt(_emptyCell);

    [Benchmark]
    public IReadOnlyList<SudokuCellId> Conflicts() => _game.Conflicts();

    [Benchmark]
    public SudokuBoardSnapshot DomainSnapshot() => _game.Snapshot();

    [Benchmark]
    public SudokuPlayerExperienceSnapshot PlayerSnapshot() => _player.Snapshot();

    [Benchmark]
    public IReadOnlyList<int> PlayerCandidatesAt() =>
        _player.CandidatesAt(_emptyCell.Row, _emptyCell.Column);

    [Benchmark]
    public SudokuPlayerExperienceService CreatePlayerSession() =>
        new();

    [Benchmark]
    public SudokuEntryResult EnterAndClear()
    {
        var result = _game.Enter(_emptyCell, new SudokuSymbolId(_legalSymbol));
        _game.Clear(_emptyCell);
        return result;
    }
}

[MemoryDiagnoser]
public class SudokuPencilMarkBenchmarks
{
    private SudokuPencilMarks _marks = null!;
    private SudokuCellId _cell;
    private SudokuSymbolId _symbol;

    [GlobalSetup]
    public void Setup()
    {
        _marks = new SudokuPencilMarks();
        _cell = new SudokuCellId(4, 4);
        _symbol = new SudokuSymbolId(7);
    }

    [Benchmark]
    public bool AddRemoveRoundTrip()
    {
        var added = _marks.Add(_cell, _symbol);
        _marks.Remove(_cell, _symbol);
        return added;
    }

    [Benchmark]
    public IReadOnlyList<SudokuSymbolId> SnapshotMarks() => _marks.At(_cell);
}

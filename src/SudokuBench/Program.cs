using BenchmarkDotNet.Running;
using TheSingularityWorkshop.Benchmarks.GUI.SudokuBench;

BenchmarkSwitcher.FromAssembly(typeof(SudokuDomainBenchmarks).Assembly).Run(args);

# R12 · Measured performance improvement

## Baseline and change

The PodPoint method calculated trigonometric functions for each requested
satellite button position. Positions are fixed for a level, so Delivery now
calculates valid positions once at construction and reuses them. Out-of-range
indices retain the previous calculation behavior.

## Method

Performance/Program.cs makes 2,000,000 PodPoint calls for level 20 per sample.
Each run warms up twice, takes seven timed samples with Stopwatch, and reports
the median and a checksum. Both versions ran in Release mode on the same
Mac, Arm64, .NET runtime 10.0.13. The baseline used the source before caching,
and the optimized run used the current source.

## Results

| Version | Median |
|---|---:|
| Before | 21.577 ms |
| After | 3.680 ms |

The median fell by approximately 82.9% in this microbenchmark. Both checksums
matched. Raw samples are in PerformanceBefore.txt and PerformanceAfter.txt.

This measures one calculation under repeated calls. It does not establish
a frame-rate improvement in Unity. Use the Unity Profiler for frame timings
and rendering costs.

## Repeat

From a Git clone with the baseline commit available, run
`bash Performance/run-comparison.sh`. The script compares the original
Delivery.cs at commit 23717afa2b87091d21c5efdf1990e998d3345047 against the
current version in separate temporary projects. Timings vary by machine.

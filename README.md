# SonicDiff code showcase

I built SonicDiff as a Windows desktop application for inspecting audio spectra, estimating bandwidth cutoffs and comparing acoustic fingerprints. This folder contains a curated code showcase, not the complete application.

## Selected samples

- `SpectralTransform.cs` — Hann-windowed FFT magnitude extraction and spectral cutoff estimation with NAudio.
- `LocalizationService.cs` — Polish and English UI dictionaries with a runtime language switch.
- `RelayCommand.cs` — a small MVVM command implementation with optional execution conditions.

The full application is available for download at [xaerdnax.github.io/sonicdiff-download](https://xaerdnax.github.io/sonicdiff-download/).

Created by Andrea Kuliberda.

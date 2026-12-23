# SonicDiff

**[PL]** Aplikacja desktopowa dla systemu Windows (C# / .NET 8 / WPF) stworzona do analizy widma częstotliwości (FFT), wykrywania sztucznie podbijanych plików bezstratnych (upscaled FLAC/WAV) oraz wyszukiwania akustycznych duplikatów w lokalnej bibliotece muzycznej. To repozytorium zawiera wybrane fragmenty kodu pokazujące warstwę przetwarzania sygnału (DSP), lokalizację interfejsu oraz architekturę MVVM.

**[EN]** A Windows desktop utility (C# / .NET 8 / WPF) built for inspecting audio frequency spectra (FFT), detecting upscaled lossless files (FLAC/WAV transcoded from lossy sources), and identifying acoustic duplicates across local music libraries. This repository contains selected code samples highlighting the DSP engine, runtime localization, and MVVM architecture.

Pobieranie / Download: [xaerdnax.github.io/sonicdiff-download](https://xaerdnax.github.io/sonicdiff-download/)

---

## Wybrane moduły / Selected Modules

* **`SpectralTransform.cs`** - Dekodowanie próbek PCM przy użyciu biblioteki NAudio, okno Hanna, obliczanie szybkiej transformaty Fouriera (FFT) oraz algorytm wyznaczania realnej częstotliwości odcięcia pasma *(PCM decoding via NAudio, Hann windowing, FFT magnitude extraction, and bandwidth cutoff estimation)*.
* **`LocalizationService.cs`** - Słowniki językowe PL / EN umożliwiające przełączanie języka całego interfejsu w locie bez ponownego uruchamiania aplikacji *(Polish and English resource dictionaries with instant runtime UI switching)*.
* **`RelayCommand.cs`** - Lekka implementacja wzorca `ICommand` wspierająca asynchroniczne i warunkowe wiązanie akcji w widoku WPF *(Lightweight `ICommand` implementation supporting conditional execution and MVVM data binding)*.

---

## Stack technologiczny / Tech Stack

* **Język i framework / Language & Framework:** C#, .NET 8, WPF (XAML)
* **Przetwarzanie audio / Audio DSP:** NAudio (FFT, dekodowanie strumieni audio)
* **Architektura / Architecture:** MVVM, wielowątkowość (`Task` / `IProgress<T>`)

---

Autor / Author: **Andrea Kuliberda**

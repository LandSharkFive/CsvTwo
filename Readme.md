# CsvTwo

A lightweight .NET 10.0 console application demonstrating generic, strongly-typed CSV file persistence and in-memory CRUD (Create, Read, Update, Delete) operations across multiple data models.

## Features

* **Generic CSV Engine:** `CsvStore.Load<T>` and `CsvStore.Save<T>` decouple file I/O, line iteration, and error handling from model-specific parsing and formatting logic.
* **Strongly-Typed Data Models:** Uses immutable C# `record` types (`Student` and `Car`) with non-destructive mutation (`with` expressions) for updates.
* **Atomic File Persistence:** Writes data to a temporary `.tmp` file using UTF-8 (without BOM) encoding before atomically replacing the target CSV file.
* **Input Sanitization:** Automatically strips delimiter and control characters (commas, quotes, tabs, carriage returns, and newlines) from string fields to preserve CSV structural integrity.
* **Culture-Invariant Parsing:** Uses `CultureInfo.InvariantCulture` to ensure consistent integer and decimal parsing across different system locales.
* **Detailed Error Context:** Wraps row-level parsing exceptions in a `FormatException` that reports both the exact line number and the raw line content.

## Generic Helpers

The project builds upon simple CSV handling by introducing generic `Load<T>` and `Save<T>` helpers. By passing delegate functions (`Func<List<string>, T>` and `Func<T, string>`) for parsing and formatting, a single `CsvStore` engine cleanly manages distinct entity types (`Student` and `Car`) in separate CSV files.


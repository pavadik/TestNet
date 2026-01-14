# Pull Request

## Summary

Describe what this PR changes and why.

## Type of change

- [ ] Bug fix
- [ ] New benchmark/test
- [ ] Refactor / maintenance
- [ ] Documentation

## How to test

Commands run:

```bash
dotnet build -c Release TestNet.sln
# optional:
# dotnet run -c Release --project Net8App/PerformanceTest/PerformanceTest.csproj
# dotnet run -c Release --project Net9App/PerformanceTest/PerformanceTest.csproj
# dotnet run -c Release --project Net10App/PerformanceTest/PerformanceTest.csproj
# dotnet run --project ResultsComparator/ResultsComparator.csproj
```

## Checklist

- [ ] Builds in `Release`
- [ ] Changes are minimal and focused
- [ ] Updated docs/README if needed
- [ ] No generated artifacts committed (e.g., `bin/`, `obj/`, benchmark outputs)

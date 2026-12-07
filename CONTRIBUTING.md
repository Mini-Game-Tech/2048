# Contributing

Thank you for considering contributing to the 2048 game project! Your help is appreciated.

## Ways to Contribute

### Reporting Issues

- Use the [issue tracker](https://github.com/your-org/2048/issues) to report bugs or suggest features
- Include clear steps to reproduce any bugs
- Describe the expected vs. actual behavior
- Mention your environment (OS, .NET version, etc.)

### Development

1. **Fork the repository** and create your branch from `main`
2. **Run the project** locally to understand the current state
3. **Make your changes** following the project's coding style
4. **Test your changes** thoroughly
5. **Commit with clear messages** describing what and why

### Pull Request Process

1. Update the README.md if needed (for new features)
2. Ensure all tests pass
3. Update the code of conduct/security documentation if relevant
4. Submit a Pull Request with a clear description of changes

### Development Setup

```bash
# Clone your fork
git clone https://github.com/your-username/2048.git
cd 2048

# Restore dependencies
dotnet restore

# Run the project
dotnet run
```

### Coding Style

- Follow the existing C# coding conventions in the project
- Use proper naming conventions (PascalCase for types, camelCase for methods/variables)
- Keep changes focused and modular
- Add comments for complex logic

## Project Structure Guidelines

- **Core/**: Game logic and state management
- **Rendering/**: Visual presentation and input handling
- **Program.cs**: Entry point only
- Keep the separation of concerns between game logic and rendering

## Thank You!

Any contribution, big or small, helps improve the game for everyone.
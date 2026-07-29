using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Abg.Bindings
{
    internal readonly struct BindingDefinition
    {
        public readonly string SourcePath;
        public readonly string BindingType;
        public readonly string DestinationPath;
        public readonly BindingParameters Parameters;

        public BindingDefinition(string destinationPath, string bindingType, string sourcePath,
            BindingParameters parameters)
        {
            SourcePath = sourcePath;
            DestinationPath = destinationPath;
            BindingType = bindingType;
            Parameters = parameters;
        }
    }

    internal struct BindingParser
    {
        private static readonly char[] bindingDirectionOnlyChars = new[] { '+', '=' };
        private static readonly char[] parameterValueNotChars = new[] { ',', ')' };

        private string paths;
        private int position;

        public BindingParser(string paths, int position = 0)
        {
            this.paths = paths;
            this.position = position;
        }

        public bool IsEnd => position >= paths.Length;

        public bool TryParse(out BindingDefinition definition)
        {
            SkipWhiteSpaces();
            definition = default;
            if (position == paths.Length)
                return false;

            TrySkipChar(',');

            if (!ReadWithFilter<PathFilter>(out var destinationPath))
            {
                BindingDiagnostic.Error($"Property path expected at {position} in \'{paths}\'");
                return false;
            }

            SkipWhiteSpaces();
            if (!ReadBindingDirection(out var bindingType))
            {
                BindingDiagnostic.Error(
                    $"Binding type ('=' | '+=' | '=+' | '+=+') expected at {position} in \'{paths}\'");
                return false;
            }

            SkipWhiteSpaces();
            if (!ReadWithFilter<PathFilter>(out var sourcePath))
            {
                BindingDiagnostic.Error($"Property path expected at {position} in \'{paths}\'");
                return false;
            }

            if (!ReadParameters(out var parameters))
                return false;

            definition = new BindingDefinition(
                destinationPath.ToString(),
                bindingType,
                sourcePath.ToString(),
                parameters);
            return true;
        }

        private bool ReadParameters(out BindingParameters parameters)
        {
            SkipWhiteSpaces();
            if (!TrySkipChar('('))
                return true;

            parameters = default;

            while (true)
            {
                SkipWhiteSpaces();
                ReadOnlySpan<char> identifier = default;
                if (!ReadWithFilter<IdentifierFilter>(out identifier))
                    break;
                SkipWhiteSpaces();
                if (!TrySkipChar('='))
                    break;
                ReadOnlySpan<char> value = default;
                if (!ReadWithFilter(new NotCharsFilter(parameterValueNotChars), out value))
                    break;
                parameters.Set(identifier.ToString(), value.ToString());
            }

            if (!TrySkipChar(')'))
            {
                BindingDiagnostic.Error($"Property path expected at {position} in \'{paths}\'");
                return false;
            }

            return true;
        }

        private bool ReadBindingDirection(out string direction)
        {
            if (!ReadWithFilter(new OnlyCharsFilter(bindingDirectionOnlyChars), out ReadOnlySpan<char> span)
                || span.Length > 3)
            {
                direction = default;
                return false;
            }

            switch (span.Length)
            {
                case 1 when span[0] == '=':
                    direction = "=";
                    return true;
                case 2 when span[0] == '+' && span[1] == '=':
                    direction = "+=";
                    return true;
                case 2 when span[0] == '=' && span[1] == '+':
                    direction = "=+";
                    return true;
                case 3 when span[0] == '+' && span[1] == '=' && span[2] == '+':
                    direction = "+=+";
                    return true;
                default:
                    direction = default;
                    return false;
            }
        }

        private bool ReadWithFilter<TFilter>(out ReadOnlySpan<char> value)
            where TFilter : struct, IFilter
        {
            var filter = default(TFilter);
            if (ReadWithFilter(filter, out ReadOnlySpan<char> span))
            {
                value = span.ToString();
                return true;
            }

            value = default;
            return false;
        }

        // private bool ReadWithFilter<TFilter>(out string value)
        //     where TFilter : struct, IFilter
        // {
        //     var filter = default(TFilter);
        //     if (ReadWithFilter(filter, out ReadOnlySpan<char> span))
        //     {
        //         value = span.ToString();
        //         return true;
        //     }
        //
        //     value = default;
        //     return false;
        // }

        private bool ReadWithFilter<TFilter>(TFilter filter, out ReadOnlySpan<char> value)
            where TFilter : struct, IFilter
        {
            var position = this.position;
            if (position >= paths.Length)
            {
                value = default;
                return false;
            }

            var c = paths[position];
            var index = 0;
            while (filter.Accept(c, index++) && position <= paths.Length)
            {
                position += 1;
                if (position >= paths.Length)
                    break;
                c = paths[position];
            }

            if (position == this.position)
            {
                value = null;
                return false;
            }

            value = paths.AsSpan(this.position, position - this.position);
            this.position = position;
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool TrySkipChar(char c)
        {
            if (position >= paths.Length || paths[position] != c)
            {
                return false;
            }

            position++;
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void SkipWhiteSpaces()
        {
            while (position < paths.Length && Char.IsWhiteSpace(paths[position]))
                position++;
        }

        private interface IFilter
        {
            bool Accept(char c, int charIndex);
        }

        private struct PathFilter : IFilter
        {
            private char previousChar;

            public bool Accept(char c, int charIndex)
            {
                if (charIndex == 0)
                    return char.IsLetter(c) || c == '_';
                var result = char.IsLetterOrDigit(c) || c == '_' || c == '.';
                if (result && c == '.' && c == previousChar)
                    return false;
                previousChar = c;
                return result;
            }
        }

        private struct IdentifierFilter : IFilter
        {
            public bool Accept(char c, int charIndex)
            {
                if (charIndex == 0)
                    return char.IsLetter(c) || c == '_';
                return char.IsLetterOrDigit(c) || c == '_';
            }
        }

        private struct NotCharsFilter : IFilter
        {
            private char[] exceptChars;

            public NotCharsFilter(char[] exceptChars)
            {
                this.exceptChars = exceptChars;
            }

            public bool Accept(char c, int charIndex)
            {
                foreach (var exceptChar in exceptChars)
                {
                    if (exceptChar == c)
                        return false;
                }

                return true;
            }
        }

        private struct OnlyCharsFilter : IFilter
        {
            private char[] includeChars;

            public OnlyCharsFilter(char[] includeChars)
            {
                this.includeChars = includeChars;
            }

            public bool Accept(char c, int charIndex)
            {
                foreach (var includeChar in includeChars)
                {
                    if (includeChar == c)
                        return true;
                }

                return false;
            }
        }
    }
}
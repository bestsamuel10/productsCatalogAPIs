namespace ProductCatalog.Domain.ValueObjects
{
    public record SKU
    {
        public string Code { get; }

        public SKU(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("SKU cannot be empty");
            if (code.Length < 5)
                throw new ArgumentException("SKU must be at least 5 characters");

            Code = code;
        }

        public override string ToString() => Code;
    }
}

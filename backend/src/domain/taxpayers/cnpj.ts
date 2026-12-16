/**
 * Brazilian company registration number (CNPJ).
 *
 * Supports both the legacy numeric format and the alphanumeric format introduced
 * by Receita Federal (Brazil's federal revenue service) from July 2026.
 *
 * The first 12 characters may be digits or uppercase letters; the last 2 are numeric
 * check digits. Each character is converted to its char code minus 48, which keeps
 * digits unchanged and makes the modulo-11 algorithm work for letters as well.
 */
export class Cnpj {
  private static readonly baseLength = 12;
  private static readonly firstCheckDigitWeights = [
    5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2,
  ];
  private static readonly secondCheckDigitWeights = [
    6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2,
  ];
  private static readonly layout = /^[0-9A-Z]{12}[0-9]{2}$/;

  private constructor(
    /** Unformatted, uppercase value (14 characters). */
    readonly value: string,
  ) {}

  /** Value formatted as XX.XXX.XXX/XXXX-XX. */
  get formatted(): string {
    const v = this.value;
    return `${v.slice(0, 2)}.${v.slice(2, 5)}.${v.slice(5, 8)}/${v.slice(8, 12)}-${v.slice(12)}`;
  }

  static parse(input: string | null | undefined): Cnpj {
    const cnpj = Cnpj.tryParse(input);
    if (!cnpj) {
      throw new Error(`'${input}' is not a valid CNPJ.`);
    }
    return cnpj;
  }

  static tryParse(input: string | null | undefined): Cnpj | null {
    if (!input?.trim()) {
      return null;
    }

    const normalized = input.replace(/[./\- ]/g, '').toUpperCase();

    if (
      !Cnpj.layout.test(normalized) ||
      Cnpj.hasAllCharactersEqual(normalized)
    ) {
      return null;
    }

    const firstCheckDigit = Cnpj.calculateCheckDigit(
      normalized.slice(0, Cnpj.baseLength),
      Cnpj.firstCheckDigitWeights,
    );
    const secondCheckDigit = Cnpj.calculateCheckDigit(
      normalized.slice(0, Cnpj.baseLength + 1),
      Cnpj.secondCheckDigitWeights,
    );

    if (
      Number(normalized[12]) !== firstCheckDigit ||
      Number(normalized[13]) !== secondCheckDigit
    ) {
      return null;
    }

    return new Cnpj(normalized);
  }

  equals(other: Cnpj): boolean {
    return this.value === other.value;
  }

  toString(): string {
    return this.formatted;
  }

  private static hasAllCharactersEqual(value: string): boolean {
    return value.split('').every((character) => character === value[0]);
  }

  private static calculateCheckDigit(
    characters: string,
    weights: number[],
  ): number {
    const sum = characters
      .split('')
      .reduce(
        (total, character, index) =>
          total + (character.charCodeAt(0) - 48) * weights[index],
        0,
      );
    const remainder = sum % 11;
    return remainder < 2 ? 0 : 11 - remainder;
  }
}

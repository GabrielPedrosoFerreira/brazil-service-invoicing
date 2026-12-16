import { Cnpj } from './cnpj.js';

describe('Cnpj', () => {
  describe('tryParse', () => {
    it.each([
      ['11.222.333/0001-81', '11222333000181'],
      ['11222333000181', '11222333000181'],
      ['12.ABC.345/01DE-35', '12ABC34501DE35'],
      ['12abc34501de35', '12ABC34501DE35'],
    ])('accepts %s and normalizes it to %s', (input, expectedValue) => {
      expect(Cnpj.tryParse(input)?.value).toBe(expectedValue);
    });

    it.each([
      null,
      undefined,
      '',
      '   ',
      '11.222.333/0001-82',
      '12.ABC.345/01DE-36',
      '1122233300018',
      '112223330001811',
      '11222333000A81',
      '12ABC34501DEAB',
      '00000000000000',
      '11.222.333#0001-81',
    ])('rejects %s', (input) => {
      expect(Cnpj.tryParse(input)).toBeNull();
    });
  });

  it('formats the value with the standard mask', () => {
    const cnpj = Cnpj.parse('12abc34501de35');

    expect(cnpj.formatted).toBe('12.ABC.345/01DE-35');
    expect(cnpj.toString()).toBe(cnpj.formatted);
  });

  it('throws when parsing an invalid value', () => {
    expect(() => Cnpj.parse('11.222.333/0001-00')).toThrow(
      'is not a valid CNPJ',
    );
  });

  it('compares by normalized value', () => {
    expect(
      Cnpj.parse('11.222.333/0001-81').equals(Cnpj.parse('11222333000181')),
    ).toBe(true);
  });
});

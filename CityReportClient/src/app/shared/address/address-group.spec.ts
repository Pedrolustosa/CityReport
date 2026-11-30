import { TestBed } from '@angular/core/testing';
import { NonNullableFormBuilder } from '@angular/forms';
import { Address } from '../../core/models/user.models';
import { addressFromGroup, createAddressGroup, patchAddress } from './address-group';

const address: Address = {
  postalCode: '01001-000',
  street: 'Praça da Sé',
  number: '100',
  complement: null,
  neighborhood: 'Sé',
  city: 'São Paulo',
  state: 'SP',
  country: 'BR',
  ibgeStateCode: '35',
  ibgeMunicipalityCode: null,
  latitude: null,
  longitude: null
};

describe('address group', () => {
  const create = () => createAddressGroup(TestBed.inject(NonNullableFormBuilder));

  it('is invalid while empty and valid once filled', () => {
    const group = create();
    expect(group.invalid).toBe(true);

    patchAddress(group, address);
    expect(group.valid).toBe(true);
  });

  it('converts empty optional values back to null', () => {
    const group = create();
    patchAddress(group, address);

    expect(addressFromGroup(group)).toEqual(address);
  });

  it('resets the group when the address is null', () => {
    const group = create();
    patchAddress(group, address);

    patchAddress(group, null);

    expect(group.controls.street.value).toBe('');
    expect(group.controls.country.value).toBe('BR');
  });
});

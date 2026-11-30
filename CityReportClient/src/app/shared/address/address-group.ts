import { NonNullableFormBuilder, Validators } from '@angular/forms';
import { Address } from '../../core/models/user.models';

export function createAddressGroup(fb: NonNullableFormBuilder) {
  return fb.group({
    postalCode: ['', [Validators.required, Validators.pattern(/^\d{5}-?\d{3}$/)]],
    street: ['', [Validators.required, Validators.maxLength(200)]],
    number: ['', [Validators.required, Validators.maxLength(20)]],
    complement: ['', [Validators.maxLength(100)]],
    neighborhood: ['', [Validators.required, Validators.maxLength(100)]],
    city: ['', [Validators.required, Validators.maxLength(100)]],
    state: ['', [Validators.required, Validators.maxLength(2)]],
    country: ['BR', [Validators.required, Validators.maxLength(2)]],
    ibgeStateCode: [''],
    ibgeMunicipalityCode: [''],
    latitude: [null as number | null],
    longitude: [null as number | null]
  });
}

export type AddressGroup = ReturnType<typeof createAddressGroup>;

export function addressFromGroup(group: AddressGroup): Address {
  const value = group.getRawValue();
  return {
    ...value,
    complement: value.complement || null,
    ibgeStateCode: value.ibgeStateCode || null,
    ibgeMunicipalityCode: value.ibgeMunicipalityCode || null
  };
}

export function patchAddress(group: AddressGroup, address: Address | null): void {
  if (!address) {
    group.reset();
    return;
  }

  group.setValue({
    postalCode: address.postalCode,
    street: address.street,
    number: address.number,
    complement: address.complement ?? '',
    neighborhood: address.neighborhood,
    city: address.city,
    state: address.state,
    country: address.country,
    ibgeStateCode: address.ibgeStateCode ?? '',
    ibgeMunicipalityCode: address.ibgeMunicipalityCode ?? '',
    latitude: address.latitude,
    longitude: address.longitude
  });
}

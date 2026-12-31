import type { BreweryLocation } from '../breweries.server';

// stateProvinceCode holds the full ISO 3166-2 code (for example PT-16), which reads as
// noise to people, so addresses use the subdivision name.
export const formatBreweryAddress = (location: BreweryLocation): string => {
    const streetLine = location.addressLine2
        ? `${location.addressLine1}, ${location.addressLine2}`
        : location.addressLine1;

    return `${streetLine}, ${location.cityName}, ${location.stateProvinceName} ${location.postalCode}, ${location.countryName}`;
};

export const formatCityState = (
    location: Pick<BreweryLocation, 'cityName' | 'stateProvinceName'>,
): string => `${location.cityName}, ${location.stateProvinceName}`;

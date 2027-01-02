Feature: Brewery Management
As an authenticated user
I want to create, view, update and delete brewery posts
So that I can share information about breweries with the community

Background:
    Given the API is running

Scenario: Successful brewery creation
    Given I have an existing account
    And I am logged in
    And a city exists
    When I create a brewery with values:
        | BreweryName        | Description           | AddressLine1 | PostalCode |
        | Roundhouse Brewery  | A cozy local brewery | 123 Main St  | 90210      |
    Then the response has HTTP status 201
    And the response JSON should have "breweryName" equal "Roundhouse Brewery"

Scenario: Brewery creation fails without authentication
    Given a city exists
    When I create a brewery with values:
        | BreweryName | Description | AddressLine1 | PostalCode |
        | No Auth Brew | A brewery   | 1 Nowhere St | 00000      |
    Then the response has HTTP status 401

Scenario: Brewery creation fails with a non-existent city
    Given I have an existing account
    And I am logged in
    When I create a brewery with a non-existent city
    Then the response has HTTP status 404

Scenario: Retrieve an existing brewery by ID
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    When I retrieve the brewery by ID
    Then the response has HTTP status 200
    And the response JSON should have "breweryName" equal "Test Brewery"

Scenario: A brewery with no beers has a beer count of zero
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    Then every brewery read should show a beer count of 0

Scenario: The beer count includes each beer of the brewery
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And the brewery has a beer
    And the brewery has a beer
    And I rate the brewery 4
    Then every brewery read should show a beer count of 2

Scenario: Updating a brewery returns its beer count
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And the brewery has a beer
    When I update the brewery with values:
        | BreweryName      | Description          |
        | Renamed Brewery  | An updated description |
    Then the response has HTTP status 200
    And the returned brewery should show a beer count of 1

Scenario: Retrieving a non-existent brewery returns not found
    When I retrieve a brewery by a non-existent ID
    Then the response has HTTP status 404

Scenario: Anonymous visitors can read the brewery count
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    When I request the brewery count
    Then the response has HTTP status 200
    And the response payload should be a number of at least 1

Scenario: Owner can update their brewery
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    When I update the brewery with values:
        | BreweryName      | Description          |
        | Renamed Brewery  | An updated description |
    Then the response has HTTP status 200
    And the response JSON should have "breweryName" equal "Renamed Brewery"

Scenario: A different user cannot update someone else's brewery
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And I am logged in as a different user
    When I update the brewery with values:
        | BreweryName | Description |
        | Hijacked    | Nope        |
    Then the response has HTTP status 403

Scenario: Updating a non-existent brewery returns not found
    Given I have an existing account
    And I am logged in
    When I update a non-existent brewery
    Then the response has HTTP status 404

Scenario: Updating a brewery with a stale row version is rejected
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And I have updated the brewery once
    When I update the brewery with values:
        | BreweryName | Description   |
        | Stale Write | Stale details |
    Then the response has HTTP status 409

Scenario: Updating a brewery with a non-existent city returns not found
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    When I update the brewery with a non-existent city
    Then the response has HTTP status 404

Scenario: Listing the brewery types
    When I list the brewery types
    Then the response has HTTP status 200
    And the listed brewery types include "Contract"

Scenario: Creating a brewery records its details
    Given I have an existing account
    And I am logged in
    And a city exists
    When I create a brewery with year 1998, type "Large-scale" and website "https://brewery.example.com"
    Then the response has HTTP status 201
    And the response JSON should have "breweryType" equal "Large-scale"
    And the response JSON should have "website" equal "https://brewery.example.com"

Scenario: Creating a brewery with an unknown type is rejected
    Given I have an existing account
    And I am logged in
    And a city exists
    When I create a brewery with year 1998, type "Winery" and website "https://brewery.example.com"
    Then the response has HTTP status 404
    And the response JSON should have "message" equal "Brewery type not found."

Scenario: Owner can set and clear the brewery details
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    When I set the brewery details to year 1998, type "Brewpub" and website "https://brewery.example.com"
    Then the response has HTTP status 200
    And retrieving the brewery by ID should show year 1998, type "Brewpub" and website "https://brewery.example.com"
    When I clear the brewery details
    Then the response has HTTP status 200
    And retrieving the brewery by ID should show no brewery details

Scenario: An unknown brewery type is rejected
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    When I set the brewery details to year 1998, type "Winery" and website "https://brewery.example.com"
    Then the response has HTTP status 404
    And the response JSON should have "message" equal "Brewery type not found."
    And retrieving the brewery by ID should show no brewery details

Scenario: A website that is not a web URL is rejected
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    When I set the brewery details to year 1998, type "Brewpub" and website "javascript:alert(1)"
    Then the response has HTTP status 400
    And retrieving the brewery by ID should show no brewery details

Scenario: Owner can delete their brewery
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    When I delete the brewery
    Then the response has HTTP status 200
    And retrieving the brewery by ID should now return HTTP status 404

Scenario: Owner can delete their brewery when it has ratings
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And I rate the brewery 4
    When I delete the brewery
    Then the response has HTTP status 200
    And retrieving the brewery by ID should now return HTTP status 404

Scenario: Deleting a brewery that still has beers is rejected
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And the brewery has a beer
    When I delete the brewery
    Then the response has HTTP status 409
    And retrieving the brewery by ID should now return HTTP status 200

Scenario: A different user cannot delete someone else's brewery
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And I am logged in as a different user
    When I delete the brewery
    Then the response has HTTP status 403

Scenario: Deleting a non-existent brewery returns not found
    Given I have an existing account
    And I am logged in
    When I delete a non-existent brewery
    Then the response has HTTP status 404

Scenario: Submitting a rating records it
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    When I rate the brewery 4
    Then the response has HTTP status 204
    And retrieving the brewery by ID should show your rating as 4

Scenario: Submitting a new rating replaces the previous one
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And I rate the brewery 4
    When I rate the brewery 2
    Then the response has HTTP status 204
    And retrieving the brewery by ID should show your rating as 2
    And retrieving the brewery by ID should show 1 rating

Scenario: A rating outside 1-5 is rejected
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    When I rate the brewery 6
    Then the response has HTTP status 400

Scenario: Rating requires authentication
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    When an anonymous visitor rates the brewery 5
    Then the response has HTTP status 401

Scenario: Rating a brewery with a deleted account returns not found
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And I am logged in as a different user
    When I delete my account
    And I rate the brewery 4
    Then the response has HTTP status 404
    And the response JSON should have "message" equal "User not found."

Scenario: Rating a non-existent brewery returns not found
    Given I have an existing account
    And I am logged in
    When I rate a non-existent brewery 5
    Then the response has HTTP status 404

Scenario: The average rating reflects multiple raters
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And I rate the brewery 4
    And I am logged in as a different user
    When I rate the brewery 2
    Then retrieving the brewery by ID should show an average rating of 3 from 2 ratings

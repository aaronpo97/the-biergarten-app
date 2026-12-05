Feature: Beer Management
As a registered user
I want to create and retrieve beer posts
So that beers exist for ratings, check-ins and discovery features

Background:
    Given the API is running

Scenario: Successful beer creation
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    When I create a beer with values:
        | Name        | Description         | Abv | Ibu |
        | Spec Helles | A soft, bready lager | 4.9 | 18  |
    Then the response has HTTP status 201
    And the response JSON should have "name" equal "Spec Helles"

Scenario: Beer creation fails without authentication
    Given a beer style exists
    When I create a beer for a non-existent brewery
    Then the response has HTTP status 401

Scenario Outline: Beer creation fails with invalid values
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    When I create a beer with values:
        | Name   | Description   | Abv   | Ibu   |
        | <Name> | A description | <Abv> | <Ibu> |
    Then the response has HTTP status 400

    Examples:
        | Name     | Abv  | Ibu |
        |          | 5    | 20  |
        | Too Hot  | 67.5 | 20  |
        | Too Sour | 5    | 121 |

Scenario: Beer creation fails with a non-existent brewery
    Given I have an existing account
    And I am logged in
    And a beer style exists
    When I create a beer for a non-existent brewery
    Then the response has HTTP status 404

Scenario: Beer creation fails with a non-existent beer style
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    When I create a beer with a non-existent beer style
    Then the response has HTTP status 404

Scenario: Anonymous visitors can retrieve a beer by ID
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    When an anonymous visitor retrieves the beer by ID
    Then the response has HTTP status 200
    And the response JSON should have "name" equal "Test Beer"

Scenario: Retrieving a non-existent beer returns not found
    When an anonymous visitor retrieves a beer by a non-existent ID
    Then the response has HTTP status 404

Scenario: Anonymous visitors can list the beers of one brewery
    Given I have an existing account
    And I am logged in
    And a city exists
    And a beer style exists
    And another brewery has a beer
    And I have created a brewery
    And I have created a beer
    When an anonymous visitor lists the beers of the brewery
    Then the response has HTTP status 200
    And every listed beer belongs to the brewery
    And the listed beers include the created beer

Scenario: Listing the beers of a non-existent brewery returns not found
    When an anonymous visitor lists the beers of a non-existent brewery
    Then the response has HTTP status 404

Scenario: Anonymous visitors can list beer styles
    Given a beer style exists
    When an anonymous visitor lists the beer styles
    Then the response has HTTP status 200
    And the listed beer styles include the fixture style

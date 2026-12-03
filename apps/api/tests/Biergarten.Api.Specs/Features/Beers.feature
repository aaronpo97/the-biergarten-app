Feature: Beer Management
As a registered user
I want to create beer posts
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

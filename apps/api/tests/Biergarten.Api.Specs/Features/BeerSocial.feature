Feature: Beer Social
As a registered user
I want to rate beers and remove my rating
So that my opinion of a beer can change over time

Background:
    Given the API is running

Scenario: Rating a beer records it
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    When I rate the beer 4
    Then the response has HTTP status 204
    And the beer should have these ratings from me:
        | Rating | Active |
        | 4      | true   |

Scenario: A new score closes the previous rating
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And I rate the beer 4
    When I rate the beer 2
    Then the response has HTTP status 204
    And the beer should have these ratings from me:
        | Rating | Active |
        | 4      | false  |
        | 2      | true   |

Scenario: The same score twice changes nothing
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And I rate the beer 4
    When I rate the beer 4
    Then the response has HTTP status 204
    And the beer should have these ratings from me:
        | Rating | Active |
        | 4      | true   |

Scenario: Removing a rating closes it
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And I rate the beer 4
    When I remove my rating of the beer
    Then the response has HTTP status 204
    And the beer should have these ratings from me:
        | Rating | Active |
        | 4      | false  |

Scenario: Removing a rating that does not exist changes nothing
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    When I remove my rating of the beer
    Then the response has HTTP status 204

Scenario: A new score closes a rating whose start is not in the past
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And my rating of the beer is 4 and starts in one hour
    When I rate the beer 2
    Then the response has HTTP status 204
    And my closed rating of the beer should end 1 millisecond after it starts
    And my active rating of the beer should start when my closed rating ends

Scenario: Removing a rating whose start is not in the past closes it
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And my rating of the beer is 4 and starts in one hour
    When I remove my rating of the beer
    Then the response has HTTP status 204
    And my closed rating of the beer should end 1 millisecond after it starts

Scenario Outline: A beer rating outside 1-5 is rejected
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    When I rate the beer <Rating>
    Then the response has HTTP status 400

    Examples:
        | Rating |
        | 0      |
        | 6      |

Scenario: Rating a beer requires authentication
    When an anonymous visitor rates a beer 4
    Then the response has HTTP status 401

Scenario: Removing a beer rating requires authentication
    When an anonymous visitor removes a beer rating
    Then the response has HTTP status 401

Scenario: Rating a non-existent beer returns not found
    Given I have an existing account
    And I am logged in
    When I rate a non-existent beer 4
    Then the response has HTTP status 404

Scenario: Rating a beer with a deleted account returns not found
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And I am logged in as a different user
    When I delete my account
    And I rate the beer 4
    Then the response has HTTP status 404
    And the response JSON should have "message" equal "User not found."

Scenario: Removing a rating of a non-existent beer returns not found
    Given I have an existing account
    And I am logged in
    When I remove my rating of a non-existent beer
    Then the response has HTTP status 404

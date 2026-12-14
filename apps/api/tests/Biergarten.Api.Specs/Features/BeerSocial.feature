Feature: Beer Social
As a registered user
I want to comment on beers, rate them and like them
So that I can share my opinion of a beer and change it over time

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

Scenario: Commenting on a beer returns the new comment
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    When I comment "  A crisp finish.  " on the beer
    Then the response has HTTP status 201
    And the created comment should be "A crisp finish." by me

Scenario: Comments are listed newest first in pages
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And I comment "First" on the beer
    And I comment "Second" on the beer
    And I comment "Third" on the beer
    When an anonymous visitor lists the comments of the beer
    Then the response has HTTP status 200
    And the listed comments should be "Third, Second, First"
    When an anonymous visitor lists the comments of the beer with limit 2 and offset 1
    Then the response has HTTP status 200
    And the listed comments should be "Second, First"

Scenario: A comment of 250 characters is accepted
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    When I comment 250 characters on the beer
    Then the response has HTTP status 201

Scenario: An empty comment is rejected
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    When I comment "" on the beer
    Then the response has HTTP status 400

Scenario: A whitespace-only comment is rejected
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    When I comment 3 spaces on the beer
    Then the response has HTTP status 400

Scenario: A comment of 251 characters is rejected
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    When I comment 251 characters on the beer
    Then the response has HTTP status 400

Scenario Outline: A comment page outside the limits is rejected
    When an anonymous visitor lists the comments of a beer with limit <Limit> and offset <Offset>
    Then the response has HTTP status 400

    Examples:
        | Limit | Offset |
        | 0     | 0      |
        | 101   | 0      |
        | 10    | -1     |

Scenario: Commenting on a beer requires authentication
    When an anonymous visitor comments on a beer
    Then the response has HTTP status 401

Scenario: Commenting on a non-existent beer returns not found
    Given I have an existing account
    And I am logged in
    When I comment on a non-existent beer
    Then the response has HTTP status 404
    And the response JSON should have "message" equal "Beer not found."

Scenario: Listing the comments of a non-existent beer returns not found
    When an anonymous visitor lists the comments of a non-existent beer
    Then the response has HTTP status 404

Scenario: Commenting with a deleted account returns not found
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And I am logged in as a different user
    When I delete my account
    And I comment "Crisp." on the beer
    Then the response has HTTP status 404
    And the response JSON should have "message" equal "User not found."

Scenario: Liking a beer records it
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    When I like the beer
    Then the response has HTTP status 204
    And the beer should have 1 active and 0 closed likes from me

Scenario: Liking a beer twice keeps one active like
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And I like the beer
    When I like the beer
    Then the response has HTTP status 204
    And the beer should have 1 active and 0 closed likes from me

Scenario: Unliking a beer closes the like
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And I like the beer
    When I unlike the beer
    Then the response has HTTP status 204
    And the beer should have 0 active and 1 closed likes from me

Scenario: Unliking a beer without a like changes nothing
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    When I unlike the beer
    Then the response has HTTP status 204
    And the beer should have 0 active and 0 closed likes from me

Scenario: Unliking a like whose start is not in the past closes it
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And my like of the beer starts in one hour
    When I unlike the beer
    Then the response has HTTP status 204
    And my closed like of the beer should end 1 millisecond after it starts

Scenario: Liking a beer requires authentication
    When an anonymous visitor likes a beer
    Then the response has HTTP status 401

Scenario: Unliking a beer requires authentication
    When an anonymous visitor unlikes a beer
    Then the response has HTTP status 401

Scenario: Liking a non-existent beer returns not found
    Given I have an existing account
    And I am logged in
    When I like a non-existent beer
    Then the response has HTTP status 404
    And the response JSON should have "message" equal "Beer not found."

Scenario: Unliking a non-existent beer returns not found
    Given I have an existing account
    And I am logged in
    When I unlike a non-existent beer
    Then the response has HTTP status 404

Scenario: Liking a beer with a deleted account returns not found
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And I am logged in as a different user
    When I delete my account
    And I like the beer
    Then the response has HTTP status 404
    And the response JSON should have "message" equal "User not found."

Scenario: Every beer read shows the ratings and likes of several users
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And I rate the beer 5
    And I like the beer
    And I am logged in as a different user
    And I rate the beer 2
    And I like the beer
    And I am logged in
    Then every beer read should show me these values:
        | averageRating | ratingCount | likeCount | yourRating | youLiked |
        | 3.5           | 2           | 2         | 5          | true     |
    And every beer read should show an anonymous visitor these values:
        | averageRating | ratingCount | likeCount | yourRating | youLiked |
        | 3.5           | 2           | 2         | null       | null     |

Scenario: A removed rating and an unliked like are left out of the aggregates
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And I am logged in as a different user
    And I rate the beer 4
    And I have removed my rating of the beer
    And I like the beer
    And I have unliked the beer
    Then every beer read should show me these values:
        | averageRating | ratingCount | likeCount | yourRating | youLiked |
        | null          | 0           | 0         | null       | false    |

Scenario: Updating a beer returns its ratings and likes
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And I rate the beer 4
    And I like the beer
    When I update the beer with values:
        | Name    | Description | Abv | Ibu |
        | Renamed | New details | 5.0 | 20  |
    Then the response has HTTP status 200
    And the returned beer should show these values:
        | averageRating | ratingCount | likeCount | yourRating | youLiked |
        | 4             | 1           | 1         | 4          | true     |

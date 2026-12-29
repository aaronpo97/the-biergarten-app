Feature: Featured Brewery
As a visitor on the breweries index page
I want to get the featured brewery from a dedicated endpoint
So that the "Featured brewery" card shows a brewery

The fallback is the most recently posted brewery. It is returned when today has no featured brewery.

Background:
    Given the API is running

Scenario: Today's featured brewery is returned instead of the fallback
    Given a chosen brewery and a newer fallback brewery
    And the chosen brewery is featured today
    When a client calls GET "/api/brewery/featured"
    Then the response has HTTP status 200
    And the response contains the chosen brewery

Scenario: With no featured brewery today, the fallback is returned
    Given a chosen brewery and a newer fallback brewery
    And no brewery is featured today
    When a client calls GET "/api/brewery/featured"
    Then the response has HTTP status 200
    And the response contains the fallback brewery

Scenario: Deleting today's featured brewery returns the fallback
    Given a chosen brewery and a newer fallback brewery
    And the chosen brewery is featured today
    When the chosen brewery is deleted
    Then the featured record stays with no brewery
    When a client calls GET "/api/brewery/featured"
    Then the response has HTTP status 200
    And the response contains the fallback brewery

Scenario: Deleting a past featured brewery keeps its record
    Given a chosen brewery and a newer fallback brewery
    And the chosen brewery was featured on a past day
    When the chosen brewery is deleted
    Then the featured record stays with no brewery
    And the featured record keeps its start and end times

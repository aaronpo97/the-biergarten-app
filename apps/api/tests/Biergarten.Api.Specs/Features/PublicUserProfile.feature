Feature: Public User Profile
As a client of the API
I want to read a user's public-facing profile
So that a public profile page can render without exposing private account fields

Background:
    Given the API is running

Scenario: Public profile exposes only allowlisted fields
    Given I have registered a new account
    And I have a valid access token for my account
    When I retrieve the public profile by ID
    Then the response has HTTP status 200
    And the public profile response should match the registered account
    And the response JSON should have "biography" equal ""
    And the response JSON should have "avatarUrl" equal ""
    And the response JSON should have "coverPhotoUrl" equal ""
    And the response JSON should not contain "email"
    And the response JSON should not contain "dateOfBirth"

Scenario: Public profile exposes the location a user set
    Given I have registered a new account
    And I have a valid access token for my account
    And a city exists
    And I have set my location to that city
    When I retrieve the public profile by ID
    Then the response has HTTP status 200
    And the public profile response should carry that city as my location

Scenario: Public profile exposes the location to an anonymous caller
    Given I have registered a new account
    And I have a valid access token for my account
    And a city exists
    And I have set my location to that city
    When I retrieve the public profile by ID without authentication
    Then the response has HTTP status 200
    And the public profile response should carry that city as my location

Scenario: Public profile drops the location once a user clears it
    Given I have registered a new account
    And I have a valid access token for my account
    And a city exists
    And I have set my location to that city
    And I have cleared my location
    When I retrieve the public profile by ID
    Then the response has HTTP status 200
    And the public profile response should carry no location

Scenario: Setting the location to a non-existent city is rejected
    Given I have registered a new account
    When I set my location to a city that does not exist
    Then the location update should fail with a not-found error

Scenario: Listing user accounts exposes each account's location
    Given I have registered a new account
    And I have a valid access token for my account
    And a city exists
    And I have set my location to that city
    When I list user accounts
    Then the response has HTTP status 200
    And my listed account should carry that city as its location

Scenario: Public profile exposes the uploaded cover photo
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded a cover photo
    When I retrieve the public profile by ID
    Then the response has HTTP status 200
    And the public profile response should carry my current cover photo

Scenario: Public profile exposes the current cover photo after it is replaced
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded a cover photo
    And I have uploaded a new cover photo, replacing the previous one
    When I retrieve the public profile by ID
    Then the response has HTTP status 200
    And the public profile response should carry my current cover photo
    And the public profile response should not carry my previous cover photo

Scenario: Replacing a cover photo that became active at or after the current time succeeds
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded a cover photo
    And my current cover photo became active in the future
    And I have uploaded a new cover photo, replacing the previous one
    When I retrieve the public profile by ID
    Then the response has HTTP status 200
    And the public profile response should carry my current cover photo

Scenario: Concurrent cover-photo uploads leave exactly one active cover photo
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded 5 cover photos at the same time
    Then my cover-photo history should contain 5 cover photos with exactly one active

Scenario: Fetching the cover photo without authentication succeeds
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded a cover photo
    When I retrieve the public profile by ID without authentication
    Then the response has HTTP status 200
    And the public profile response should carry my current cover photo

Scenario: A different user can read someone else's cover photo
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded a cover photo
    And I am logged in as a different user
    When I retrieve the public profile by ID
    Then the response has HTTP status 200
    And the public profile response should carry my current cover photo

Scenario: Listing user accounts exposes each account's cover photo
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded a cover photo
    When I list user accounts
    Then the response has HTTP status 200
    And my listed account should carry my current cover photo

Scenario: The avatar and the cover photo are served as separate photos
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded an avatar
    And I have uploaded a cover photo
    When I retrieve the public profile by ID
    Then the response has HTTP status 200
    And the public profile response should carry my current avatar
    And the public profile response should carry my current cover photo

Scenario: A profile with no location and no cover photo still returns
    Given I have registered a new account
    When I retrieve the public profile by ID without authentication
    Then the response has HTTP status 200
    And the response JSON should have "coverPhotoUrl" equal ""
    And the public profile response should carry no location

Scenario: The caller's own account omits the cover-photo graph
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded a cover photo
    When I retrieve my own account
    Then the response has HTTP status 200
    And the response JSON should not contain "userCoverPhoto"

Scenario: Public profile exposes the uploaded avatar
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded an avatar
    When I retrieve the public profile by ID
    Then the response has HTTP status 200
    And the public profile response should carry my current avatar

Scenario: Public profile exposes the current avatar after it is replaced
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded an avatar
    And I have uploaded a new avatar, replacing the previous one
    When I retrieve the public profile by ID
    Then the response has HTTP status 200
    And the public profile response should carry my current avatar
    And the public profile response should not carry my previous avatar

Scenario: Replacing an avatar that became active at or after the current time succeeds
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded an avatar
    And my current avatar became active in the future
    And I have uploaded a new avatar, replacing the previous one
    When I retrieve the public profile by ID
    Then the response has HTTP status 200
    And the public profile response should carry my current avatar

Scenario: Concurrent avatar uploads leave exactly one active avatar
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded 5 avatars at the same time
    Then my avatar history should contain 5 avatars with exactly one active

Scenario: Fetching the avatar without authentication succeeds
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded an avatar
    When I retrieve the public profile by ID without authentication
    Then the response has HTTP status 200
    And the public profile response should carry my current avatar

Scenario: A different user can read someone else's avatar
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded an avatar
    And I am logged in as a different user
    When I retrieve the public profile by ID
    Then the response has HTTP status 200
    And the public profile response should carry my current avatar

Scenario: Listing user accounts exposes each account's avatar
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded an avatar
    When I list user accounts
    Then the response has HTTP status 200
    And my listed account should carry my current avatar

Scenario: Listing user accounts exposes each account's biography
    Given I have registered a new account
    And I have a valid access token for my account
    And I have set my biography to "Drinks lagers."
    When I list user accounts
    Then the response has HTTP status 200
    And my listed account should carry my biography

Scenario: Public profile for a non-existent account returns not found
    Given I have registered a new account
    And I have a valid access token for my account
    When I retrieve the public profile by a non-existent ID
    Then the response has HTTP status 404

Scenario: Fetching the public profile without authentication succeeds
    Given I have registered a new account
    When I retrieve the public profile by ID without authentication
    Then the response has HTTP status 200
    And the response JSON should have "avatarUrl" equal ""
    And the response JSON should not contain "email"
    And the response JSON should not contain "dateOfBirth"

Scenario: A different user can read someone else's public profile
    Given I have registered a new account
    And I am logged in as a different user
    When I retrieve the public profile by ID
    Then the response has HTTP status 200
    And the response JSON should not contain "email"
    And the response JSON should not contain "dateOfBirth"

Scenario: Fetching my own account without authentication is rejected
    When I retrieve my own account without authentication
    Then the response has HTTP status 401

Scenario: Listing user accounts without authentication is rejected
    When I list user accounts without authentication
    Then the response has HTTP status 401

Scenario: Listing user accounts as an authenticated user excludes private fields
    Given I have registered a new account
    And I have a valid access token for my account
    When I list user accounts
    Then the response has HTTP status 200
    And the response JSON should contain "avatarUrl"
    And the response JSON should not contain "email"
    And the response JSON should not contain "dateOfBirth"

Scenario: The caller can fetch their own account
    Given I have registered a new account
    And I have a valid access token for my account
    When I retrieve my own account
    Then the response has HTTP status 200
    And the public profile response should match the registered account

Scenario: The caller's own account omits the avatar graph
    Given I have registered a new account
    And I have a valid access token for my account
    And I have uploaded an avatar
    When I retrieve my own account
    Then the response has HTTP status 200
    And the response JSON should not contain "userAvatar"

Scenario: The caller's own account omits the follow counts
    Given I have registered a new account
    And I have a valid access token for my account
    When I retrieve my own account
    Then the response has HTTP status 200
    And the response JSON should not contain "followerCount"
    And the response JSON should not contain "followingCount"

Scenario: Public profile exposes zero follow counts for a new account
    Given I have registered a new account
    When I retrieve the public profile by ID without authentication
    Then the response has HTTP status 200
    And the response JSON should contain "followerCount"
    And the response JSON should contain "followingCount"

Scenario: The account endpoint serves the caller named by the access token
    Given I have registered a new account
    And I am logged in as a different user
    When I retrieve my own account
    Then the response has HTTP status 200
    And the account response should be for a different account than the registered one

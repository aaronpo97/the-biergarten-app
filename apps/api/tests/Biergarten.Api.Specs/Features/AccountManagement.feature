Feature: Account Management
As an authenticated user
I want to change my username, email address, password and profile, or delete my account
So that I stay in control of my account data

Background:
    Given the API is running
    And I have registered a new account
    And I have a valid access token for my account

Scenario: Changing the username succeeds and is visible on the account
    When I change my username to a new unique username
    Then the response has HTTP status 200
    And the response JSON should have "message" equal "Username updated successfully."
    When I retrieve my own account
    Then the response has HTTP status 200
    And the retrieved account should have the new username

Scenario: Changing the username to one that is already taken is rejected
    Given another account exists
    When I change my username to the other account's username
    Then the response has HTTP status 409

Scenario: Changing the username to an invalid value is rejected
    When I change my username to "ab"
    Then the response has HTTP status 400

Scenario: Changing the email address marks the new address as unconfirmed
    Given I have a valid confirmation token for my account
    And I have confirmed my account
    When I change my email to a new unique address
    Then the response has HTTP status 200
    And the response JSON should have "message" equal "Email updated successfully."
    And the response payload should report the email as unconfirmed
    When I retrieve my own account
    Then the response has HTTP status 200
    And the retrieved account should have the new email

Scenario: Changing the email address to one that is already in use is rejected
    Given another account exists
    When I change my email to the other account's email
    Then the response has HTTP status 409

Scenario: Changing the email address to an invalid value is rejected
    When I change my email to "not-an-email"
    Then the response has HTTP status 400

Scenario: Changing the password replaces the old password
    When I change my password from "Password1!" to "NewPassword2@"
    Then the response has HTTP status 200
    And the response JSON should have "message" equal "Password updated successfully."
    When I log in with the password "NewPassword2@"
    Then the response has HTTP status 200
    When I log in with the password "Password1!"
    Then the response has HTTP status 401

Scenario: Changing the password with the wrong current password is rejected
    When I change my password from "Wrong1!password" to "NewPassword2@"
    Then the response has HTTP status 401
    When I log in with the password "Password1!"
    Then the response has HTTP status 200

Scenario: Changing the password to a weak password is rejected
    When I change my password from "Password1!" to "weak"
    Then the response has HTTP status 400

Scenario: Changing the password to the current password is rejected
    When I change my password from "Password1!" to "Password1!"
    Then the response has HTTP status 400

Scenario: Updating the profile changes the names
    When I update my profile with first name "Updated", last name "Person" and date of birth "1985-05-05"
    Then the response has HTTP status 200
    And the response JSON should have "message" equal "Profile updated successfully."
    When I retrieve my own account
    Then the response has HTTP status 200
    And the response JSON should have "firstName" equal "Updated"
    And the response JSON should have "lastName" equal "Person"

Scenario: Updating the profile with a date of birth under 19 years is rejected
    When I update my profile with first name "Updated", last name "Person" and date of birth "{underage_date}"
    Then the response has HTTP status 400

Scenario: Updating the profile with an empty first name is rejected
    When I update my profile with first name "", last name "Person" and date of birth "1985-05-05"
    Then the response has HTTP status 400

Scenario: Deleting the account removes it
    When I delete my account
    Then the response has HTTP status 200
    And the response JSON should have "message" equal "Account deleted successfully."
    When I retrieve the public profile by ID without authentication
    Then the response has HTTP status 404
    When I log in with the password "Password1!"
    Then the response has HTTP status 401

Scenario: Deleting an account that still owns a brewery is rejected
    Given a city exists
    And I have created a brewery
    When I delete my account
    Then the response has HTTP status 409
    When I retrieve the public profile by ID without authentication
    Then the response has HTTP status 200

Scenario: Deleting an account removes its likes and ratings
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And I rate the beer 5
    And I like the beer
    And I rate the brewery 5
    And I have a valid access token for my account
    And I rate the beer 4
    And I rate the beer 2
    And I like the beer
    And I have unliked the beer
    And I like the beer
    And I rate the brewery 3
    And I rate the brewery 2
    And my account has an active and a closed like of the brewery
    When I delete my account
    Then the response has HTTP status 200
    And my account should have these like and rating rows:
        | table           | active | closed |
        | Beer likes      | 0      | 0      |
        | Beer ratings    | 0      | 0      |
        | Brewery likes   | 0      | 0      |
        | Brewery ratings | 0      | 0      |
    And every beer read should show an anonymous visitor these values:
        | averageRating | ratingCount | likeCount |
        | 5             | 1           | 1         |
    And retrieving the brewery by ID should show an average rating of 5 from 1 ratings

Scenario: A rejected account deletion keeps its likes and ratings
    Given I have an existing account
    And I am logged in
    And a city exists
    And I have created a brewery
    And a beer style exists
    And I have created a beer
    And I rate the beer 5
    And I like the beer
    And I rate the brewery 5
    And I have a valid access token for my account
    And I rate the beer 4
    And I rate the beer 2
    And I like the beer
    And I have unliked the beer
    And I like the beer
    And I rate the brewery 3
    And I rate the brewery 2
    And my account has an active and a closed like of the brewery
    And I comment "Crisp." on the beer
    When I delete my account
    Then the response has HTTP status 409
    And my account should have these like and rating rows:
        | table           | active | closed |
        | Beer likes      | 1      | 1      |
        | Beer ratings    | 1      | 1      |
        | Brewery likes   | 1      | 1      |
        | Brewery ratings | 1      | 1      |

Scenario Outline: Account endpoints reject requests without an access token
    When I send an HTTP request "<method>" to "<url>" with body:
        """
        {}
        """
    Then the response has HTTP status 401

    Examples:
        | method | url                |
        | PATCH  | /api/auth/username |
        | PATCH  | /api/auth/email    |
        | PATCH  | /api/auth/password |
        | PATCH  | /api/auth/profile  |
        | DELETE | /api/auth/account  |

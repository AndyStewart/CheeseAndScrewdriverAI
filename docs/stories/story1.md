# Cheese browsing

The deployable unit is the browsing story: it delivers the complete list without splitting the same visitor outcome into artificial steps.

## Epic: Browse cheeses

### Card

As a visitor, I want to browse a selection of cheeses so that I can decide what cheese to buy.

### Confirmation

1. Given cheeses are available, when a visitor browses the selection, then they can see the available cheeses and their names, descriptions and prices.
2. Given no cheeses are available, when a visitor browses the selection, then they see "No cheese available".

### Conversation

- Anyone can browse without signing in.
- Prices are shown in GBP per item.
- The first version shows the full list only. Cheese details, search, filtering, basket, purchasing, selection management and load-error handling are out of scope.

## Story 1: View the cheese selection

### Card

As a visitor, I want to see the cheese selection so that I can decide what cheese to buy.

### Confirmation

1. Given one or more cheeses are available, when I visit the selection without signing in, then I see the full list with each cheese's name, description and price in GBP per item.
2. Given no cheeses are available, when I visit the selection, then I see "No cheese available".

### Conversation

- This story has the same scope and exclusions as the epic.

## Dependencies

None.

# Screwdriver browsing

The deployable unit is the story: it extends the existing selection with screwdrivers in the same list.

## Story 2: View screwdrivers alongside cheeses

### Card

As a visitor, I want to see screwdrivers in the same list as cheeses so that I can decide what to buy from the products on offer.

### Confirmation

1. Given cheeses and screwdrivers are available, when I visit the selection without signing in, then I see one combined list. Each available item appears once with its own name, description and price in GBP per item.
2. Given only cheeses or only screwdrivers are available, when I visit the selection, then I see just those items and no empty-state message.
3. Given neither is available, when I visit the selection, then I see "No products available". This replaces "No cheese available" from Story 1.

### Conversation

- The list is combined, with no sections or headings. Visitors tell products apart by name and description; no ordering rule or visual distinction by type is required.
- Available products come from sample data only for now.
- Out of scope, as in Story 1: details, search, filtering, basket, purchasing, selection management and load-error handling.
- Sample screwdriver products are seeded with the cheese selection.

## Dependencies

Story 1 -> Story 2: Story 2 extends the cheese list that Story 1 delivers. Story 1 is already complete.

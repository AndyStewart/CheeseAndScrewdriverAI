# Cheese expiry dates

The deployable unit is the story: showing expiry dates and their status together gives visitors a useful way to spot cheeses going off soon.

## Story 4: See cheese expiry dates

### Card

As a visitor, I want to see the expiry dates for cheeses so that I can see which cheeses are going off soon.

### Confirmation

1. Given the product list, when I view a cheese, then it shows its expiry date as DD/MM/YYYY.
2. Given a cheese expires today or within the next 3 days, when I view it, then it carries a "Going off soon" label alongside its date, not colour alone.
3. Given a cheese's expiry date is before today, when I view the list, then it is still listed and marked "Expired" instead of "Going off soon".
4. Given a screwdriver, when I view it, then no expiry date is shown.

### Conversation

- Anyone can view the list without signing in.
- "Within 3 days" means today through today plus 3 days inclusive, using the UK local date. For example, if today is 24/12, 27/12 is soon and 28/12 is not.
- Every cheese, including those in existing databases, gets an expiry date from sample data. Sample dates are illustrative.
- Expiry dates and statuses are shown in the product list only, not the basket.
- Out of scope: sorting or filtering by expiry, hiding expired cheeses, blocking expired cheeses from the basket, editing dates and notifications. Expired cheeses remain addable to the basket.

## Dependencies

Story 2 -> Story 4: Story 4 needs the combined product list from Story 2. Story 2 is already complete.

# Basket

The deployable unit is the story: adding products and seeing the basket with its total is one vertical slice, and neither half is useful alone.

## Story 3: Add products to a basket and see the total

### Card

As a visitor, I want to add a product to my basket and see what's in it and the total so that I know what I'm about to buy.

### Confirmation

1. Given products are listed, when I click Add on a product, then it appears as a new line in the basket panel on the same page, showing its name and price in GBP per item.
2. Given I add the same product twice, when I view the basket, then it shows two separate lines.
3. Given my basket has items, when I view it, then it shows the total in GBP, which is the sum of all line prices and updates after each add.
4. Given I haven't added anything, when I view the page, then the basket shows "Your basket is empty" and no total.

### Conversation

- Anyone can use the basket without signing in.
- The basket lasts for the current browser session only. It is lost when the browser is closed, and it isn't shared between browsers.
- Every product in the list has an Add action, cheeses and screwdrivers alike.
- The basket is a panel on the same page as the product list.
- Out of scope: removing items, changing quantities, checkout, stock limits, shipping, tax and discounts.

## Dependencies

Story 2 -> Story 3: Story 3 needs the combined product list from Story 2. Story 2 is already complete.

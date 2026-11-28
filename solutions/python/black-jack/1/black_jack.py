def value_of_card(card):
    if card in ('J', 'Q', 'K'):
        return 10
    if card == 'A':
        return 1
    return int(card)
def higher_card(card_one, card_two):
    val_one = value_of_card(card_one)
    val_two = value_of_card(card_two)
    if val_one > val_two:
        return card_one
    if val_two > val_one:
        return card_two
    return (card_one, card_two)
def value_of_ace(card_one, card_two):
    if card_one == 'A' or card_two == 'A':
        return 1
    total = value_of_card(card_one) + value_of_card(card_two)
    if total + 11 <= 21:
        return 11
    return 1
def is_blackjack(card_one, card_two):
    ten_cards = ('10', 'J', 'Q', 'K')
    return (card_one == 'A' and card_two in ten_cards) or (card_two == 'A' and card_one in ten_cards)
def can_split_pairs(card_one, card_two):
    return value_of_card(card_one) == value_of_card(card_two)
def can_double_down(card_one, card_two):
    total = value_of_card(card_one) + value_of_card(card_two)
    return total in (9, 10, 11)    
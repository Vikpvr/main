def exchange_money(budget, exchange_rate):
    return budget / exchange_rate
    
def get_change(budget, exchanging_value):
    return budget - exchanging_value
    
def get_value_of_bills(denomination, number_of_bills):
    return int(denomination * number_of_bills)
    
def get_number_of_bills(amount, denomination):
    return int(amount // denomination)
    
def get_leftover_of_bills(amount, denomination):
    return amount % denomination
    
def exchangeable_value(budget, exchange_rate, spread, denomination):
    actual_exchange_rate = exchange_rate * (1 + spread / 100)
    exchanged_value = budget / actual_exchange_rate
    number_of_bills = int(exchanged_value // denomination)
    return number_of_bills * denomination
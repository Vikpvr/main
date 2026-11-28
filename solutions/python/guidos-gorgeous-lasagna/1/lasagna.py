
EXPECTED_BAKE_TIME = 40
PREPARATION_TIME = 2
def bake_time_remaining(elapsed_bake_time):
    """час випікання що залишився."""
    return EXPECTED_BAKE_TIME - elapsed_bake_time
def preparation_time_in_minutes(number_of_layers):
    """час приготування в хвилинах."""
    return PREPARATION_TIME * number_of_layers
def elapsed_time_in_minutes(number_of_layers, elapsed_bake_time):
    """час приготування що минув"""
    return preparation_time_in_minutes(number_of_layers) + elapsed_bake_time
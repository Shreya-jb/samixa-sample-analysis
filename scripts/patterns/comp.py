def double(x):
    return x * 2


def plain_call(v):
    return double(v)


def in_list_comp(vs):
    return [double(v) for v in vs]


def in_generator(vs):
    return sum(double(v) for v in vs)


def in_lambda(vs):
    return list(map(lambda v: double(v), vs))

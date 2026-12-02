import functools


def tag(fn):
    @functools.wraps(fn)
    def inner(*a):
        return fn(*a)
    return inner


@tag
def tagged(x):
    return x


@staticmethod
def _unused():
    return 0


def plain_target(x):
    return x


def call_both(x):
    return tagged(x) + plain_target(x)


class Parent:
    def greet(self):
        return "hi"


class Child(Parent):
    def hello(self):
        return super().greet()

    def hello_explicit(self):
        return Parent.greet(self)

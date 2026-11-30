"""Corner cases for the Python symbol/edge extractor."""
from dataclasses import dataclass


@dataclass
class Point:
    x: int
    y: int


class Cart:
    def __init__(self):
        self.items = []

    @property
    def total(self):
        return sum(self.items)

    @staticmethod
    def tax(amount):
        return amount * 0.1

    @classmethod
    def empty(cls):
        return cls()

    def checkout(self):
        subtotal = self.total          # property access
        return Cart.tax(subtotal)      # static-method call -> Cart.tax


def main():
    cart = Cart.empty()                # classmethod call -> Cart.empty
    return cart.checkout()             # instance-method call -> Cart.checkout

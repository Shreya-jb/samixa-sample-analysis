// Class-method overloads: `send` must be ONE method symbol, called twice (inbound 2).
export class Api {
  send(x: number): number;
  send(x: string): string;
  send(x: number | string): number | string {
    return typeof x === 'number' ? x + 1 : x + '!';
  }

  call(): void {
    this.send(1);
    this.send('a');
  }
}

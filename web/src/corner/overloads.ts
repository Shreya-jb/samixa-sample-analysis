// Overload signatures + one implementation: must stay ONE function symbol,
// and the two calls below must both resolve to it (inbound = 2).
export function parse(x: number): number;
export function parse(x: string): string;
export function parse(x: number | string): number | string {
  return typeof x === 'number' ? x * 2 : x + x;
}

// Declaration merging: two interface blocks with the same name are ONE type.
export interface Box {
  a: number;
}
export interface Box {
  b: string;
}

export enum Color {
  Red,
  Green,
}

export function useThem(): Box {
  parse(1);
  parse('x');
  const col = Color.Red;
  return { a: col, b: 'y' };
}

// fresh re-analysis probe

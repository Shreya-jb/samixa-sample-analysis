// Two unrelated classes with the same method name.
export class Alpha {
  process(): void {
    console.log('A');
  }
}

export class Beta {
  process(): void {
    console.log('B');
  }
}

export function go(): void {
  const a = new Alpha();
  a.process(); // must link ONLY to Alpha.process, never Beta.process
}

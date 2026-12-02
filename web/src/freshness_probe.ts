// QA freshness probe 2026-12-02: unique names to tell which commit search reads.
export function zebraFreshnessMarker(input: string): string {
  return `zebra:${input.trim().toLowerCase()}`;
}

export function callZebraFreshness(): string {
  return zebraFreshnessMarker("Probe");
}

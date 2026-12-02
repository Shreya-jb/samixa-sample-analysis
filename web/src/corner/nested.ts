// SX-320 fixture: functions declared inside another function.
export function registerRoutes(routes: Map<string, (path: string) => string>): void {
  const forward = (path: string): string => `forwarded:${path}`;
  function audit(path: string): string {
    return `audited:${forward(path)}`;
  }
  routes.set("/tasks", forward);
  routes.set("/audit", audit);
}

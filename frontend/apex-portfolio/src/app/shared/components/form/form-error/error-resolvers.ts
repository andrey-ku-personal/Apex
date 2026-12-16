export type ErrorResolver = (error: any) => string;

export const ERROR_RESOLVERS: readonly (readonly [key: string, resolve: ErrorResolver])[] = [
  ['required', () => 'This field is required'],
  ['email', () => 'Enter a valid email'],
  ['min', (error) => `Minimum value: ${error.min}`],
  ['max', (error) => `Maximum value: ${error.max}`],
  ['minlength', (error) => `Minimum characters: ${error.requiredLength}`],
  ['maxlength', (error) => `Maximum characters: ${error.requiredLength}`],
  ['server', (error) => `${error}`],
];

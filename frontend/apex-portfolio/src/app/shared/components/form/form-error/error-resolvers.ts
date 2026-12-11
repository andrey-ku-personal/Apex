export type ErrorResolver = (error: any) => string;

export const ERROR_RESOLVERS: readonly (readonly [key: string, resolve: ErrorResolver])[] = [
  ['required', () => 'Поле обязательно для заполнения'],
  ['email', () => 'Введите корректный email'],
  ['min', (error) => `Минимальное значение: ${error.min}`],
  ['max', (error) => `Максимальное значение: ${error.max}`],
  ['minlength', (error) => `Минимум символов: ${error.requiredLength}`],
  ['maxlength', (error) => `Максимум символов: ${error.requiredLength}`],
  ['server', (error) => `${error}`],
];

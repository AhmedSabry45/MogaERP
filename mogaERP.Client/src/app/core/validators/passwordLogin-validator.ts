import { AbstractControl, ValidationErrors } from '@angular/forms';

export function passwordComplexityValidator(control: AbstractControl): ValidationErrors | null {
  const value = control.value;
  if (!value) return null;

  console.log('value:', value, 'chars:', [...value].map(c => c.charCodeAt(0)));

  const hasUpperCase = /[A-Z]/.test(value);
  const hasNumber = /\d/.test(value);
  const hasSpecialChar = /[!@#$%^&*()[\]{};:'"\\|,.<>/?`~_-]/.test(value);

  console.log('Upper:', hasUpperCase, 'Number:', hasNumber, 'Special:', hasSpecialChar);

  const errors: ValidationErrors = {};

  if (!hasUpperCase) errors['missingUpperCase'] = true;
  if (!hasNumber) errors['missingNumber'] = true;
  if (!hasSpecialChar) errors['missingSpecialChar'] = true;

  console.log('Returned errors =>', Object.keys(errors).length ? errors : null);
  return Object.keys(errors).length ? errors : null;
}

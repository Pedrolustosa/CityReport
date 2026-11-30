import { AbstractControl, FormGroup } from '@angular/forms';
import { ApiProblem } from '../../core/models/api-problem';

export function applyServerErrors(form: FormGroup, problem: ApiProblem): boolean {
  let applied = false;
  for (const [field, codes] of Object.entries(problem.errors)) {
    const control = findControl(form, field);
    if (control && codes.length > 0) {
      control.setErrors({ server: codes[0] });
      control.markAsTouched();
      applied = true;
    }
  }

  return applied;
}

function findControl(form: FormGroup, path: string): AbstractControl | null {
  const direct = form.get(path);
  if (direct) {
    return direct;
  }

  const segments = path.split('.').map((segment) => segment.charAt(0).toLowerCase() + segment.slice(1));
  return form.get(segments);
}

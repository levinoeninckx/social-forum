import { HttpClient, HttpResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of } from 'rxjs';

export const authGuard: CanActivateFn = (route, state) => {
  const http = inject(HttpClient);
  const router = inject(Router);

  return http.get("http://localhost:5165/auth/me", { withCredentials: true, observe: 'response' })
    .pipe(
      map(res => res.ok),
      catchError(_ => of(router.createUrlTree(['/login'])))
    )
;
}

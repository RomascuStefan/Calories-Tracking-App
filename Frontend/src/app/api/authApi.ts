import { apiFetch } from './httpClient';
import type { LoginReq } from './contracts/request/LoginReq';
import type { RegisterReq } from './contracts/request/RegisterReq';
import type { AuthResp } from './contracts/response/AuthResp';

export function login(req: LoginReq) {
  return apiFetch<AuthResp>('/Auth/login', {
    method: 'POST',
    body: JSON.stringify(req),
  });
}

export function register(req: RegisterReq) {
  return apiFetch<AuthResp>('/Auth/register', {
    method: 'POST',
    body: JSON.stringify(req),
  });
}

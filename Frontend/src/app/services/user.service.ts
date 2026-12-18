import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { UserCreateDTO } from '../models/user.model';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private http = inject(HttpClient);

  constructor() { }

  registerUser(userData: UserCreateDTO) {
    return this.http.post('http://localhost:5031/Users', userData);
  }
}

import { Component, inject } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgxMaskDirective } from 'ngx-mask';
import { UserService } from '../../../services/user.service';
import { UserCreateDTO, UserType } from '../../../models/user.model';
import { ToastService } from '../../../services/toast.service';

@Component({
  selector: 'app-user-registration',
  imports: [ ReactiveFormsModule, NgxMaskDirective ],
  templateUrl: './user-registration.component.html',
  styleUrl: './user-registration.component.css',
})
export class UserRegistrationComponent {
  private readonly fb = inject(NonNullableFormBuilder);
  private userService = inject(UserService);
  private toastService = inject(ToastService);

  formData: UserCreateDTO = {
    name: '',
    mobilePhone: '',
    type: UserType.Customer
  };

  protected readonly registrationForm = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3)]],
    mobilePhone: ['', [Validators.required]],
    //type: [0, [Validators.required]]
    type: [0, [Validators.required, Validators.min(1), Validators.max(4)]]
  });

 protected onSubmit(): void {
    if (this.registrationForm.valid) {
      const userPayload = this.registrationForm.getRawValue();
      userPayload.type = Number(userPayload.type);

      console.log('Dados prontos para o Backend:', userPayload);

      this.userService.registerUser(userPayload).subscribe({
        next: (response) => {
          console.log('Sucesso! Usuário criado:', response);
          this.toastService.show('Cadastro realizado com sucesso!', 'success');
          this.registrationForm.reset();
        },
        error: (err) => {
          console.error('Erro ao enviar para o backend:', err);
          this.toastService.show('Erro ao realizar o cadastro.', 'error');
        }
      });

    } else {
      console.warn('Formulário inválido. Corrija os erros antes de enviar.');
    }
  }
}

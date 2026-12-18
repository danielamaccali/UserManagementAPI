export enum UserType {
  Admin = 1,
  Customer = 2,
  Manager = 3,
  Bartender = 4
}

export interface UserCreateDTO {
  name: string;
  mobilePhone: string;
  type: UserType;
}
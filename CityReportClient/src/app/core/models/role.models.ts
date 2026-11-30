export interface Role {
  name: string;
  permissions: string[];
  isLocked: boolean;
}

export interface RolesOverview {
  roles: Role[];
  availablePermissions: string[];
}

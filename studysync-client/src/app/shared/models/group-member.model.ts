import { User } from './user.model';

export interface GroupMember {
  groupId: number;
  joinedAt: string;
  user: User;
}

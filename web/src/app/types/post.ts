import { User } from "./user";

export type Post = {
    id: string;
    userId: string;
    user: User;
    content: string;
}

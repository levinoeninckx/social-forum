import { Post } from "./post";
import { User } from "./user";

export type Topic = {
    id: string;
    title: string;
    userId: string;
    user: User;
    posts: Post[];
    isArchived: boolean;
}

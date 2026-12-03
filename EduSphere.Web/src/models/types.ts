export interface Enrollment {courseId:number; code:string; title:string; studentId:number; studentName:string; enrolledAt:string}
export interface Login { email:string; password:string }
export interface Registration extends Login {name:string; dateOfBirth:string; designation:'Teacher'|'Student'}
export interface Session {token:string; expiresAt:string; userId:number; name:string; email:string; role:'Teacher'|'Student'}
export interface CourseInput {code:string; title:string; description:string; credits:number}
export interface Course extends CourseInput {id:number; createdByUserId:number; createdByName?:string; createdAt:string; updatedAt?:string}

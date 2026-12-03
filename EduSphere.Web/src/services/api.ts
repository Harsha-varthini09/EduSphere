import type angular from 'angular';
import type {Login,Registration,Session,Course,CourseInput,Enrollment} from '../models/types';
export function errorText(e:any):string { const d=e?.data; return (d?.errors && Object.values(d.errors).flat().join(' ')) || d?.message || d?.detail || d?.title || ({401:'Invalid credentials or expired session.',403:'Access denied.',404:'Course not found.',409:'Record already exists.',500:'Server error. Check the API.',502:'Start the ASP.NET API in Visual Studio.'} as Record<number,string>)[e?.status] || 'Request failed. Check that the API is running.'; }
export class AuthService {
 static $inject=['$http']; private session:Session|null=null;
 constructor(private http:angular.IHttpService){try{this.session=JSON.parse(sessionStorage.getItem('edu.session')||'null')}catch{this.clear()}}
 current(){if(this.session && !(Date.parse(this.session.expiresAt)>Date.now()))this.clear();return this.session}
 login(body:Login){return this.http.post<Session>('/api/Auth/login',body).then(r=>{this.session=r.data;sessionStorage.setItem('edu.session',JSON.stringify(r.data));return r.data})}
 register(body:Registration){return this.http.post('/api/Auth/register',body)}
 clear(){this.session=null;sessionStorage.removeItem('edu.session')}
}
export class CourseService {
 static $inject=['$http','auth']; constructor(private http:angular.IHttpService,private auth:AuthService){}
 private config(){return {headers:{Authorization:'Bearer '+(this.auth.current()?.token||'')}}}
 list(){return this.http.get<Course[]>('/api/Courses',this.config()).then(r=>r.data)}
 get(id:number){return this.http.get<Course>('/api/Courses/'+id,this.config()).then(r=>r.data)}
 save(body:CourseInput,id?:number){return id?this.http.put('/api/Courses/'+id,body,this.config()):this.http.post('/api/Courses',body,this.config())}
 enrollments(){return this.http.get<Enrollment[]>('/api/Enrollments',this.config()).then(r=>r.data)}
 enroll(id:number){return this.http.post('/api/Enrollments/'+id,{},this.config())}
 unenroll(id:number){return this.http.delete('/api/Enrollments/'+id,this.config())}
 remove(id:number){return this.http.delete('/api/Courses/'+id,this.config())}
}

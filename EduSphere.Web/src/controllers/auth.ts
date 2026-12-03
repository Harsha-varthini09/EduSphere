import type angular from 'angular';
import {AuthService,errorText} from '../services/api';
export class AuthController {
 static $inject=['auth','$location']; email=''; password=''; name=''; dateOfBirth:Date|null=null; designation:'Student'|'Teacher'='Student'; show=false; busy=false; error='';
 constructor(private auth:AuthService,private location:angular.ILocationService){}
 login(){this.busy=true;this.error='';this.auth.login({email:this.email,password:this.password}).then(()=>this.location.path('/dashboard')).catch(e=>this.error=errorText(e)).finally(()=>this.busy=false)}
 register(){if(!this.dateOfBirth)return;const d=this.dateOfBirth;const date=[d.getFullYear(),String(d.getMonth()+1).padStart(2,'0'),String(d.getDate()).padStart(2,'0')].join('-');this.busy=true;this.error='';this.auth.register({name:this.name,email:this.email,password:this.password,designation:this.designation,dateOfBirth:date}).then(()=>this.location.path('/login').search('registered','1')).catch(e=>this.error=errorText(e)).finally(()=>this.busy=false)}
 get registered(){return this.location.search().registered==='1'}
}

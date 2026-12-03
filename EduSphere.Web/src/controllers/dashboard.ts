import type angular from 'angular';
import {AuthService,CourseService,errorText} from '../services/api';
import type {Course,CourseInput,Enrollment} from '../models/types';
const empty=():CourseInput=>({code:'',title:'',description:'',credits:3});
export class DashboardController {
 static $inject=['auth','courses','$location','$timeout']; user; items:Course[]=[]; query=''; layout='cards'; form=empty(); editing=false; editId?:number; busy=false; saving=false; error=''; notice=''; selected?:Course; deleting?:Course; page='dashboard';
 constructor(private auth:AuthService,private courses:CourseService,private location:angular.ILocationService,private timeout:angular.ITimeoutService){this.user=auth.current();this.page=location.path().slice(1);this.restore();this.load()}
 enrollments:Enrollment[]=[]; enrollmentBusy=false; enrollmentReady=false; enrollmentError='';
 enrolled(id:number){return this.enrollments.some(e=>e.courseId===id)}
 count(id:number){return this.enrollments.filter(e=>e.courseId===id).length}
 loadEnrollments(){this.enrollmentReady=false;this.enrollmentError='';return this.courses.enrollments().then(v=>{this.enrollments=v;this.enrollmentReady=true}).catch(e=>{this.enrollmentError=errorText(e);if(e.status===401)this.fail(e)})}
 changeEnrollment(c:Course){if(this.teacher||this.enrollmentBusy||!this.enrollmentReady)return;const remove=this.enrolled(c.id);if(!remove&&this.enrollments.length>=5)return;this.enrollmentBusy=true;this.enrollmentError='';(remove?this.courses.unenroll(c.id):this.courses.enroll(c.id)).then(()=>{this.record((remove?'Unenrolled from ':'Enrolled in ')+c.code);this.toast(remove?'Enrollment removed':'Enrollment successful');return this.loadEnrollments()}).catch(e=>{this.enrollmentError=errorText(e);if(e.status===401)this.fail(e)}).finally(()=>this.enrollmentBusy=false)}
 nav=false; filterCredits:number|null=null; sort='title'; pageIndex=1; pageSize=6; bookmarks:number[]=[]; activity:string[]=[]; events:{date:string;title:string}[]=[]; eventTitle=''; eventDate:Date|null=null; month=new Date(new Date().getFullYear(),new Date().getMonth(),1); toastTimer?:angular.IPromise<any>;
 private key(){return 'edu.bento.'+this.user?.userId}
 restore(){try{const d=JSON.parse(localStorage.getItem(this.key())||'{}');this.bookmarks=d.bookmarks||[];this.activity=d.activity||[];this.events=d.events||[];this.layout=d.layout||'cards'}catch{}}
 persist(){localStorage.setItem(this.key(),JSON.stringify({bookmarks:this.bookmarks,activity:this.activity,events:this.events,layout:this.layout}))}
 toast(message:string){this.notice=message;if(this.toastTimer)this.timeout.cancel(this.toastTimer);this.toastTimer=this.timeout(()=>this.notice='',4000)}
 record(message:string){this.activity.unshift(new Date().toLocaleString()+' · '+message);this.activity=this.activity.slice(0,30);this.persist()}
 toggle(c:Course){const i=this.bookmarks.indexOf(c.id);if(i>=0)this.bookmarks.splice(i,1);else this.bookmarks.push(c.id);this.record((i>=0?'Removed bookmark ':'Bookmarked ')+c.code);this.toast(i>=0?'Bookmark removed':'Course bookmarked')}
 get filtered(){const q=this.query.toLowerCase();return this.items.filter(c=>(this.page!=='bookmarks'||this.bookmarks.includes(c.id))&&(this.page!=='enrollments'||this.enrolled(c.id))&&(!this.filterCredits||c.credits===Number(this.filterCredits))&&[c.code,c.title,c.description,c.createdByName].join(' ').toLowerCase().includes(q)).sort((a,b)=>this.sort==='credits'?b.credits-a.credits:this.sort==='code'?a.code.localeCompare(b.code):a.title.localeCompare(b.title))}
 get pages(){return Math.max(1,Math.ceil(this.filtered.length/this.pageSize))}
 get visible(){const p=Math.min(this.pageIndex,this.pages);return this.filtered.slice((p-1)*this.pageSize,p*this.pageSize)}
 get distribution(){return Array.from({length:10},(_,i)=>({credit:i+1,count:this.items.filter(c=>c.credits===i+1).length})).filter(x=>x.count)}
 get monthLabel(){return this.month.toLocaleDateString(undefined,{month:'long',year:'numeric'})}
 dateKey(d:Date){return [d.getFullYear(),String(d.getMonth()+1).padStart(2,'0'),String(d.getDate()).padStart(2,'0')].join('-')}
 get days(){const y=this.month.getFullYear(),m=this.month.getMonth();return Array.from({length:42},(_,i)=>{const d=new Date(y,m,i-this.month.getDay()+1);return {day:d.getDate(),key:this.dateKey(d),outside:d.getMonth()!==m,events:this.events.filter(e=>e.date===this.dateKey(d))}})}
 moveMonth(n:number){this.month=new Date(this.month.getFullYear(),this.month.getMonth()+n,1)}
 addEvent(){if(!this.eventDate||!this.eventTitle.trim())return;this.events.push({date:this.dateKey(this.eventDate),title:this.eventTitle.trim()});this.eventTitle='';this.eventDate=null;this.record('Added calendar event');this.toast('Event saved')}
 removeEvent(i:number){this.events.splice(i,1);this.persist();this.toast('Event removed')}
 export(){const cell=(v:unknown)=>{let s=String(v??'');if(/^[=+@\-\t\r]/.test(s))s="'"+s;return '"'+s.replace(/"/g,'""')+'"'};const csv=[['Code','Title','Description','Credits','Teacher'],...this.filtered.map(c=>[c.code,c.title,c.description,c.credits,c.createdByName])].map(r=>r.map(cell).join(',')).join('\r\n');const url=URL.createObjectURL(new Blob([csv],{type:'text/csv;charset=utf-8'}));const a=document.createElement('a');a.href=url;a.download='edusphere-courses.csv';a.click();this.timeout(()=>URL.revokeObjectURL(url),1000);this.record('Exported course catalog');this.toast('CSV exported')}
 get today(){return new Date().toLocaleDateString(undefined,{weekday:'long',month:'long',day:'numeric'})}
  get teacher(){return this.user?.role==='Teacher'} get credits(){return this.items.reduce((n,c)=>n+c.credits,0)} get mine(){return this.items.filter(c=>c.createdByUserId===this.user?.userId).length}
 fail(e:any){this.error=errorText(e);if(e?.status===401){this.auth.clear();this.location.path('/login')}}
 load(){this.loadEnrollments();this.busy=true;this.error='';this.courses.list().then(v=>this.items=v).catch(e=>this.fail(e)).finally(()=>this.busy=false)}
 open(c?:Course){this.editId=c?.id;this.form=c?{code:c.code,title:c.title,description:c.description||'',credits:c.credits}:empty();this.editing=true;this.error='';this.notice=''}
 save(){this.saving=true;this.error='';this.courses.save(this.form,this.editId).then(()=>{this.editing=false;this.toast('Course saved successfully.');this.record('Saved course '+this.form.code);this.load()}).catch(e=>this.fail(e)).finally(()=>this.saving=false)}
 detail(c:Course){this.courses.get(c.id).then(v=>this.selected=v).catch(e=>this.fail(e))}
 remove(){if(!this.deleting)return;this.saving=true;this.courses.remove(this.deleting.id).then(()=>{this.deleting=undefined;this.toast('Course deleted.');this.record('Deleted a course');this.load()}).catch(e=>this.fail(e)).finally(()=>this.saving=false)}
 logout(){this.auth.clear();this.location.path('/login').search({})}
}

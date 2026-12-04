import {test} from 'node:test';
import assert from 'node:assert/strict';
import {mkdtemp,rm} from 'node:fs/promises';
import {tmpdir} from 'node:os';
import {join} from 'node:path';
import {createApi} from './index.mjs';
const start=async file=>{const server=createApi(file);await new Promise(r=>server.listen(0,'127.0.0.1',r));return {server,url:'http://127.0.0.1:'+server.address().port};};
const close=server=>new Promise(r=>server.close(r));
function browser(base){let cookie='';return async(route,body,extra={})=>{const r=await fetch(base+route,{method:body===undefined?'GET':'POST',headers:{...(cookie?{cookie}:{}),'content-type':'application/json',...extra},...(body===undefined?{}:{body:JSON.stringify(body)})});if(r.headers.get('set-cookie'))cookie=r.headers.get('set-cookie').split(';')[0];return {status:r.status,data:await r.json(),cookie};};}
test('durable, isolated booking lifecycle with server validation',async()=>{
 const dir=await mkdtemp(join(tmpdir(),'lensora-test-')),file=join(dir,'test.sqlite');let api=await start(file);
 try{
 const a=browser(api.url),other=browser(api.url);const initial=await a('/api/state');assert.equal(initial.status,200);const {creatives}=initial.data;const c=creatives[0],p=c.packages[0];await other('/api/state');
 const booking={creativeId:c.id,packageId:p.id,shootDate:'2099-06-15',address:'12 Sample Street, Lagos',creativeBrief:'Birthday portraits with natural light',clientName:'Ada',clientEmail:'ada@example.test',clientPhone:'+2348012345678',pricing:{totalAmount:1}};
 assert.equal((await a('/api/bookings',{...booking,clientPhone:'123'})).status,400);
 assert.equal((await a('/api/bookings',{...booking,shootDate:'2020-01-01'})).status,400);
 assert.equal((await a('/api/bookings',{...booking,shootDate:'2099-02-30'})).status,400);
 assert.equal((await a('/api/bookings',{...booking,packageId:'fake'})).status,400);
 const saved=await a('/api/bookings',booking);assert.equal(saved.status,200);const b=saved.data.result;assert.equal(b.pricing.totalAmount,p.price);assert.equal(b.pricing.depositPaid,Math.round(p.price*.35));
 assert.equal((await a('/api/bookings',booking)).status,409);
 assert.equal((await other('/api/state')).data.bookings.some(x=>x.id===b.id),false);
 assert.equal((await other('/api/favorite',{bookingId:b.id,photoId:'x'})).status,404);
 assert.equal((await a('/api/status',{bookingId:b.id,status:'in_production'})).status,403);
 assert.equal((await a('/api/messages',{receiverId:c.id,content:'Hello from client'})).status,200);
 await a('/api/role',{role:'creative',creativeId:creatives[1].id});assert.equal((await a('/api/status',{bookingId:b.id,status:'in_production'})).status,403);
 await a('/api/role',{role:'creative',creativeId:c.id});assert.equal((await a('/api/status',{bookingId:b.id,status:'completed'})).status,400);
 await a('/api/messages',{receiverId:'usr-sophia-reed',content:'Hello from studio'});
 await a('/api/status',{bookingId:b.id,status:'in_production'});const delivered=await a('/api/status',{bookingId:b.id,status:'gallery_delivered'});const photo=delivered.data.state.bookings.find(x=>x.id===b.id).gallery.photos[0];assert.ok(photo);
 await a('/api/profile',{creativeId:c.id,acceptingBookings:false});
 await a('/api/role',{role:'client'});assert.equal((await a('/api/bookings',{...booking,shootDate:'2099-06-16'})).status,409);
 assert.equal((await a('/api/favorite',{bookingId:b.id,photoId:photo.id})).status,200);
 assert.equal((await a('/api/review',{bookingId:b.id,rating:5,comment:'Great demo'})).status,200);
 assert.equal((await a('/api/review',{bookingId:b.id,rating:5,comment:'Duplicate'})).status,400);
 const persisted=await a('/api/state');assert.equal(persisted.data.messages.length,2);assert.equal(persisted.data.bookings.find(x=>x.id===b.id).gallery.photos[0].favorite,true);
 assert.equal((await a('/api/messages',{receiverId:c.id,content:'blocked'},{origin:'http://evil.test'})).status,403);
 assert.equal((await a('/api/messages',{receiverId:c.id,content:'x'.repeat(70000)})).status,413);
 const cookie=persisted.cookie;await close(api.server);api=await start(file);const resumed=await fetch(api.url+'/api/state',{headers:{cookie}}).then(r=>r.json());assert.ok(resumed.bookings.some(x=>x.id===b.id));assert.equal(resumed.creatives[0].availabilitySchedule.acceptingBookings,false);
 const reset=await fetch(api.url+'/api/reset',{method:'POST',headers:{cookie,'content-type':'application/json'},body:'{}'}).then(r=>r.json());assert.equal(reset.state.bookings.some(x=>x.id===b.id),false);
 }finally{await close(api.server);await rm(dir,{recursive:true,force:true});}
});

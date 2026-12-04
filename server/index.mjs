import http from 'node:http';
import { DatabaseSync } from 'node:sqlite';
import { randomBytes, randomUUID } from 'node:crypto';
import { readFileSync, mkdirSync } from 'node:fs';
import { dirname, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
const seed = JSON.parse(readFileSync(new URL('./seed.json', import.meta.url)));
const client = {id:'usr-sophia-reed',name:'Ada Johnson',role:'client',email:'ada@example.test',avatar:seed.creatives[4].avatar};
export function createApi(dbPath = resolve('server/data/lensora.sqlite')) {
  if(dbPath !== ':memory:') mkdirSync(dirname(dbPath),{recursive:true});
  const db = new DatabaseSync(dbPath);
  db.exec('PRAGMA journal_mode=WAL; CREATE TABLE IF NOT EXISTS sessions (token TEXT PRIMARY KEY, state TEXT NOT NULL, expires INTEGER NOT NULL)');
  const fresh = () => ({...structuredClone(seed),currentUser:{...client}});
  const fail = (message,status=400) => {throw Object.assign(new Error(message),{status});};
  const text = (v,name,max=2000) => {if(typeof v!=='string'||!v.trim()||v.length>max)fail('Enter a valid '+name);return v.trim();};
  const today = () => new Intl.DateTimeFormat('en-CA',{timeZone:'Africa/Lagos',year:'numeric',month:'2-digit',day:'2-digit'}).format(new Date());
  const server = http.createServer(async(req,res)=>{
    res.setHeader('Cache-Control','no-store');res.setHeader('X-Content-Type-Options','nosniff');
    const reply=(status,value)=>{res.writeHead(status,{'Content-Type':'application/json'});res.end(JSON.stringify(value));};
    try {
      const url=new URL(req.url,'http://localhost');
      if(!url.pathname.startsWith('/api/'))return reply(404,{error:'Not found'});
      const allowedOrigins=(process.env.LENSORA_WEB_ORIGINS||'http://localhost:5173,http://127.0.0.1:5173,http://localhost:5174,http://127.0.0.1:5174').split(',');
      if(req.headers.origin && new URL(req.headers.origin).host!==req.headers.host && !allowedOrigins.includes(req.headers.origin))fail('Cross-origin request rejected',403);
      if(req.method==='GET' && url.pathname==='/api/health')return reply(200,{ok:true,storage:'sqlite'});
      let token = /(?:^|; )lensora_session=([a-f0-9]{64})(?:;|$)/.exec(req.headers.cookie||'')?.[1];
      let row=token && db.prepare('SELECT state FROM sessions WHERE token=? AND expires>?').get(token,Date.now());
      if(!row && !(req.method==='GET'&&url.pathname==='/api/state'))fail('Demo session expired. Reload to start again.',401);
      if(!row){db.prepare('DELETE FROM sessions WHERE expires<?').run(Date.now());token=randomBytes(32).toString('hex');row={state:JSON.stringify(fresh())};db.prepare('INSERT INTO sessions VALUES(?,?,?)').run(token,row.state,Date.now()+7*86400000);res.setHeader('Set-Cookie','lensora_session='+token+'; HttpOnly; SameSite=Strict; Path=/; Max-Age=604800');}
      let state=JSON.parse(row.state);
      if(req.method==='GET'&&url.pathname==='/api/state')return reply(200,state);
      if(req.method!=='POST')return reply(405,{error:'Method not allowed'});
      if(!req.headers['content-type']?.includes('application/json'))fail('JSON required',415);
      let raw='';for await(const chunk of req){raw+=chunk;if(Buffer.byteLength(raw)>65536)fail('Request too large',413);}
      let body;try{body=JSON.parse(raw);}catch{fail('Invalid JSON');}
      let result=null;
      const ownBooking=()=>{const b=state.bookings.find(b=>b.id===body.bookingId);if(!b)fail('Booking not found',404);if(state.currentUser.role==='creative'?b.creativeId!==state.currentUser.id:b.clientId!==state.currentUser.id)fail('Access denied',403);return b;};
      const requireRole=role=>{if(state.currentUser.role!==role)fail('Switch to the '+role+' demo view first',403);};
      switch(url.pathname){
        case '/api/role': {
          if(body.role==='client')state.currentUser={...client};
          else if(body.role==='creative'){const c=state.creatives.find(c=>c.id===body.creativeId)||state.creatives[0];state.currentUser={id:c.id,creativeId:c.id,name:c.name,role:'creative',avatar:c.avatar,email:'studio@example.test'};}
          else fail('Unknown demo role');break;
        }
        case '/api/reset':state=fresh();break;
        case '/api/bookings': {
          requireRole('client');const c=state.creatives.find(c=>c.id===body.creativeId);if(!c)fail('Creative not found',404);
          const p=c.packages.find(p=>p.id===body.packageId);if(!p)fail('Choose a package');
          const date=text(body.shootDate,'shoot date',10);if(!/^\d{4}-\d{2}-\d{2}$/.test(date)||Number.isNaN(Date.parse(date))||new Date(date).toISOString().slice(0,10)!==date||date<today())fail('Choose today or a future date');
          if(!c.availabilitySchedule.acceptingBookings||c.availabilitySchedule.blackoutDates.includes(date)||!c.availabilitySchedule.workingDays.includes(new Date(date+'T12:00:00Z').getUTCDay()))fail('Creative is unavailable on this date',409);
          if(state.bookings.some(b=>b.creativeId===c.id&&b.shootDate===date&&b.status!=='cancelled'))fail('This creative already has a shoot on this date. Choose another day.',409);
          const name=text(body.clientName,'name',100),email=text(body.clientEmail,'email',254),phone=text(body.clientPhone,'Nigerian phone number',20);
          if(!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email))fail('Enter a valid email');if(!/^(?:\+234|0)[789][01]\d{8}$/.test(phone.replace(/[ -]/g,'')))fail('Use a Nigerian phone number, e.g. +2348012345678');
          const address=text(body.address,'shoot address',300),brief=text(body.creativeBrief,'shoot brief',2000);
          const id=randomUUID(),total=p.price,deposit=Math.round(total*.35);
          result={id,bookingReference:'LEN-'+id.slice(0,8).toUpperCase(),creativeId:c.id,creativeName:c.name,creativeAvatar:c.avatar,creativeCategory:c.category,clientId:client.id,clientName:name,clientEmail:email,clientPhone:phone,packageId:p.id,packageName:p.name,packageDuration:p.durationHours,selectedAddOns:[],shootDate:date,timeSlot:'10:00 AM (WAT)',location:{type:'on_location',city:c.location.city,address},shootType:c.category+' shoot',creativeBrief:brief,pricing:{basePrice:total,addOnsTotal:0,serviceFee:0,tax:0,depositPaid:deposit,totalAmount:total,balanceRemaining:total-deposit,paymentStatus:'deposit_paid'},status:'confirmed',createdAt:new Date().toISOString(),timeline:[{timestamp:new Date().toISOString(),title:'Demo booking confirmed',description:'35% deposit simulated. No money collected.',completed:true}]};
          state.bookings.unshift(result);break;
        }
        case '/api/status': {
          requireRole('creative');const b=ownBooking();const next={confirmed:'in_production',in_production:'gallery_delivered',gallery_delivered:'completed'}[b.status];if(body.status!==next)fail('Invalid booking status transition');b.status=next;b.timeline.push({timestamp:new Date().toISOString(),title:next.replaceAll('_',' '),description:'Updated in the demo studio.',completed:true});
          if(next==='gallery_delivered'&&!b.gallery){const c=state.creatives.find(c=>c.id===b.creativeId);b.gallery={status:'delivered',title:b.clientName+' — sample gallery',coverPhoto:c.coverImage,deliveredAt:new Date().toISOString(),photos:c.portfolio.map(p=>({id:p.id,title:p.title,url:p.mediaUrl,favorite:false}))};}break;
        }
        case '/api/messages': {
          const content=text(body.content,'message',4000);const receiver=body.receiverId;
          if(state.currentUser.role==='client'?!state.creatives.some(c=>c.id===receiver):receiver!==client.id)fail('Unknown recipient');
          state.messages.push({id:randomUUID(),senderId:state.currentUser.id,receiverId:receiver,senderName:state.currentUser.name,senderAvatar:state.currentUser.avatar,content,timestamp:new Date().toISOString(),isRead:false});break;
        }
        case '/api/profile': {
          requireRole('creative');if(body.creativeId!==state.currentUser.id)fail('Access denied',403);const c=state.creatives.find(c=>c.id===body.creativeId);if(typeof body.acceptingBookings!=='boolean')fail('Invalid availability');c.availabilitySchedule.acceptingBookings=body.acceptingBookings;break;
        }
        case '/api/favorite': {
          requireRole('client');const b=ownBooking();const p=b.gallery?.photos.find(p=>p.id===body.photoId);if(!p)fail('Photo not found',404);p.favorite=!p.favorite;break;
        }
        case '/api/review': {
          requireRole('client');const b=ownBooking();if(!['gallery_delivered','completed'].includes(b.status))fail('Review after delivery');if(!Number.isInteger(body.rating)||body.rating<1||body.rating>5)fail('Choose a rating');const c=state.creatives.find(c=>c.id===b.creativeId);if(c.reviews.some(r=>r.id===b.id))fail('This booking already has a review');c.reviews.push({id:b.id,authorName:state.currentUser.name,authorAvatar:state.currentUser.avatar,authorRole:'Demo client',rating:body.rating,date:new Date().toISOString(),comment:text(body.comment,'review',1000),shootType:b.shootType});break;
        }
        default:return reply(404,{error:'Not found'});
      }
      db.prepare('UPDATE sessions SET state=? WHERE token=?').run(JSON.stringify(state),token);reply(200,{state,result});
    }catch(error){reply(error.status||500,{error:error.status?error.message:'Unable to save. Please try again.'});}
  });
  server.on('close',()=>db.close());return server;
}
if(process.argv[1]&&resolve(process.argv[1])===fileURLToPath(import.meta.url)){const port=Number(process.env.PORT||3001);createApi(process.env.LENSORA_DB).listen(port,'127.0.0.1',()=>console.log('Lensora API: http://127.0.0.1:'+port));}

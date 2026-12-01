package defpackage;

import android.content.Context;
import android.content.Intent;
import android.os.Handler;
import android.os.HandlerThread;
import android.os.IBinder;
import android.os.IInterface;
import android.os.RemoteException;
import com.google.android.play.core.tasks.OnCompleteListener;
import com.google.android.play.core.tasks.Task;
import com.google.android.play.core.tasks.zzi;
import java.lang.ref.WeakReference;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.concurrent.atomic.AtomicInteger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class up2 {
    public static final HashMap o = new HashMap();
    public final Context a;
    public final zm2 b;
    public final String c;
    public boolean g;
    public final Intent h;
    public final xo2 i;
    public pp2 m;
    public IInterface n;
    public final ArrayList d = new ArrayList();
    public final HashSet e = new HashSet();
    public final Object f = new Object();
    public final tn2 k = new IBinder.DeathRecipient() { // from class: tn2
        @Override // android.os.IBinder.DeathRecipient
        public final void binderDied() {
            up2 up2Var = this.zza;
            zm2 zm2Var = up2Var.b;
            String str = up2Var.c;
            int i = 0;
            zm2Var.d("reportBinderDeath", new Object[0]);
            if (up2Var.j.get() != null) {
                ui2.a();
                return;
            }
            up2Var.b.d("%s : Binder has died.", str);
            ArrayList arrayList = up2Var.d;
            int size = arrayList.size();
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                ((gn2) obj).zzc(new RemoteException(String.valueOf(str).concat(" : Binder has died.")));
            }
            arrayList.clear();
            up2Var.d();
        }
    };
    public final AtomicInteger l = new AtomicInteger(0);
    public final WeakReference j = new WeakReference(null);

    /* JADX WARN: Type inference failed for: r0v3, types: [tn2] */
    public up2(Context context, zm2 zm2Var, String str, Intent intent, xo2 xo2Var) {
        this.a = context;
        this.b = zm2Var;
        this.c = str;
        this.h = intent;
        this.i = xo2Var;
    }

    public final Handler a() {
        Handler handler;
        HashMap map = o;
        synchronized (map) {
            try {
                if (!map.containsKey(this.c)) {
                    HandlerThread handlerThread = new HandlerThread(this.c, 10);
                    handlerThread.start();
                    map.put(this.c, new Handler(handlerThread.getLooper()));
                }
                handler = (Handler) map.get(this.c);
            } catch (Throwable th) {
                throw th;
            }
        }
        return handler;
    }

    public final void b(gn2 gn2Var, final zzi zziVar) {
        synchronized (this.f) {
            this.e.add(zziVar);
            zziVar.zza().addOnCompleteListener(new OnCompleteListener() { // from class: xn2
                @Override // com.google.android.play.core.tasks.OnCompleteListener
                public final void onComplete(Task task) {
                    up2 up2Var = this.zza;
                    zzi zziVar2 = zziVar;
                    synchronized (up2Var.f) {
                        up2Var.e.remove(zziVar2);
                    }
                }
            });
        }
        synchronized (this.f) {
            try {
                if (this.l.getAndIncrement() > 0) {
                    this.b.a("Already connected to the service.", new Object[0]);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        a().post(new fo2(this, gn2Var.zzb(), gn2Var, (byte) 1));
    }

    public final void c(zzi zziVar) {
        synchronized (this.f) {
            this.e.remove(zziVar);
        }
        synchronized (this.f) {
            try {
                byte b = 0;
                if (this.l.get() > 0 && this.l.decrementAndGet() > 0) {
                    this.b.d("Leaving the connection open for other ongoing calls.", new Object[0]);
                } else {
                    a().post(new lo2(this, b));
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void d() {
        synchronized (this.f) {
            try {
                Iterator it = this.e.iterator();
                while (it.hasNext()) {
                    ((zzi) it.next()).zzd(new RemoteException(String.valueOf(this.c).concat(" : Binder has died.")));
                }
                this.e.clear();
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}

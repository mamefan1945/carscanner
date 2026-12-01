package defpackage;

import android.app.PendingIntent;
import android.content.Context;
import android.os.RemoteException;
import com.android.billingclient.api.BillingResult;
import com.google.android.datatransport.Encoding;
import com.google.android.datatransport.cct.CCTDestination;
import com.google.android.datatransport.runtime.TransportRuntime;
import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.common.api.internal.RemoteCall;
import com.google.android.gms.location.GeofencingRequest;
import com.google.android.gms.tasks.OnTokenCanceledListener;
import com.google.android.gms.tasks.TaskCompletionSource;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k23 implements u13, RemoteCall, u53, OnTokenCanceledListener, x23 {
    public Object a;
    public final Object b;

    public k23(Context context, ue3 ue3Var) {
        r23 r23Var = new r23();
        try {
            TransportRuntime.initialize(context);
            r23Var.b = TransportRuntime.getInstance().newFactory(CCTDestination.INSTANCE).c(Encoding.of("proto"), new gy2((byte) 7));
        } catch (Throwable unused) {
            r23Var.a = true;
        }
        this.b = r23Var;
        this.a = ue3Var;
    }

    @Override // defpackage.x23
    /* JADX INFO: renamed from: a, reason: collision with other method in class */
    public /* bridge */ /* synthetic */ Object mo70a() {
        return new g83((iu2) ((x23) this.a).mo70a(), q23.b((l03) this.b));
    }

    @Override // com.google.android.gms.common.api.internal.RemoteCall
    public /* synthetic */ void accept(Object obj, Object obj2) {
        ((e73) obj).p((GeofencingRequest) this.a, (PendingIntent) this.b, (TaskCompletionSource) obj2);
    }

    @Override // defpackage.u53
    public void b() {
        ((TaskCompletionSource) this.b).trySetResult(null);
    }

    @Override // defpackage.u53
    public void c(ListenerHolder listenerHolder) {
        throw new IllegalStateException();
    }

    public void d(xd3 xd3Var) {
        try {
            k(xd3Var, (ue3) this.a);
        } catch (Throwable th) {
            rz2.j("BillingLogger", "Unable to log.", th);
        }
    }

    public void e(xd3 xd3Var, int i) {
        try {
            re3 re3Var = (re3) ((ue3) this.a).j();
            re3Var.e(i);
            this.a = (ue3) re3Var.a();
            d(xd3Var);
        } catch (Throwable th) {
            rz2.j("BillingLogger", "Unable to log.", th);
        }
    }

    public void f(xd3 xd3Var, int i, long j) {
        try {
            re3 re3Var = (re3) ((ue3) this.a).j();
            re3Var.e(i);
            ue3 ue3Var = (ue3) re3Var.a();
            this.a = ue3Var;
            if (j != 0) {
                re3 re3Var2 = (re3) ue3Var.j();
                re3Var2.g(j);
                ue3Var = (ue3) re3Var2.a();
            }
            k(xd3Var, ue3Var);
        } catch (Throwable th) {
            rz2.j("BillingLogger", "Unable to log.", th);
        }
    }

    public void g(xd3 xd3Var, long j, boolean z) {
        try {
            ud3 ud3Var = (ud3) xd3Var.j();
            bf3 bf3Var = (bf3) xd3Var.x().j();
            bf3Var.c(z);
            ud3Var.e(bf3Var);
            xd3 xd3Var2 = (xd3) ud3Var.a();
            ue3 ue3Var = (ue3) this.a;
            if (j != 0) {
                re3 re3Var = (re3) ue3Var.j();
                re3Var.g(j);
                ue3Var = (ue3) re3Var.a();
            }
            k(xd3Var2, ue3Var);
        } catch (Throwable th) {
            rz2.j("BillingLogger", "Unable to log.", th);
        }
    }

    public void h(xd3 xd3Var, int i, long j, boolean z) {
        try {
            re3 re3Var = (re3) ((ue3) this.a).j();
            re3Var.e(i);
            this.a = (ue3) re3Var.a();
            ud3 ud3Var = (ud3) xd3Var.j();
            bf3 bf3Var = (bf3) xd3Var.x().j();
            bf3Var.c(z);
            ud3Var.e(bf3Var);
            xd3 xd3Var2 = (xd3) ud3Var.a();
            ue3 ue3Var = (ue3) this.a;
            if (j != 0) {
                re3 re3Var2 = (re3) ue3Var.j();
                re3Var2.g(j);
                ue3Var = (ue3) re3Var2.a();
            }
            k(xd3Var2, ue3Var);
        } catch (Throwable th) {
            rz2.j("BillingLogger", "Unable to log.", th);
        }
    }

    public void i(be3 be3Var, long j, boolean z) {
        try {
            zd3 zd3Var = (zd3) be3Var.j();
            bf3 bf3Var = (bf3) be3Var.u().j();
            bf3Var.c(z);
            zd3Var.b();
            be3.q((be3) zd3Var.zza, (jf3) bf3Var.a());
            be3 be3Var2 = (be3) zd3Var.a();
            ue3 ue3Var = (ue3) this.a;
            if (j != 0) {
                re3 re3Var = (re3) ue3Var.j();
                re3Var.g(j);
                ue3Var = (ue3) re3Var.a();
            }
            l(be3Var2, ue3Var);
        } catch (Throwable th) {
            rz2.j("BillingLogger", "Unable to log.", th);
        }
    }

    public void j(qf3 qf3Var) {
        try {
            r23 r23Var = (r23) this.b;
            lf3 lf3VarT = nf3.t();
            lf3VarT.c((ue3) this.a);
            lf3VarT.b();
            nf3.r((nf3) lf3VarT.zza, qf3Var);
            r23Var.a((nf3) lf3VarT.a());
        } catch (Throwable th) {
            rz2.j("BillingLogger", "Unable to log.", th);
        }
    }

    public void k(xd3 xd3Var, ue3 ue3Var) {
        if (xd3Var == null) {
            return;
        }
        try {
            lf3 lf3VarT = nf3.t();
            lf3VarT.c(ue3Var);
            lf3VarT.b();
            nf3.u((nf3) lf3VarT.zza, xd3Var);
            ((r23) this.b).a((nf3) lf3VarT.a());
        } catch (Throwable th) {
            rz2.j("BillingLogger", "Unable to log.", th);
        }
    }

    public void l(be3 be3Var, ue3 ue3Var) {
        if (be3Var == null) {
            return;
        }
        try {
            lf3 lf3VarT = nf3.t();
            lf3VarT.c(ue3Var);
            lf3VarT.b();
            nf3.v((nf3) lf3VarT.zza, be3Var);
            ((r23) this.b).a((nf3) lf3VarT.a());
        } catch (Throwable th) {
            rz2.j("BillingLogger", "Unable to log.", th);
        }
    }

    @Override // com.google.android.gms.tasks.OnTokenCanceledListener
    public /* synthetic */ void onCanceled() {
        try {
            ((e73) this.a).y((ListenerHolder.ListenerKey) this.b, true, new TaskCompletionSource());
        } catch (RemoteException unused) {
        }
    }

    @Override // defpackage.u53
    public ListenerHolder a() {
        return (ListenerHolder) this.a;
    }

    public /* synthetic */ k23(Object obj, Object obj2) {
        this.a = obj;
        this.b = obj2;
    }

    public k23(BillingResult billingResult, ArrayList arrayList) {
        this.a = arrayList;
        this.b = billingResult;
    }
}
